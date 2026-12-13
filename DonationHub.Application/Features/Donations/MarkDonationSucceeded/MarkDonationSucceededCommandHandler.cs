using DonationHub.Application.Abstractions;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DonationHub.Application.Features.Donations.MarkDonationSucceeded;

public class MarkDonationSucceededCommandHandler
    : IRequestHandler<
        MarkDonationSucceededCommand,
        Result<DonationDto>>
{
    private readonly IAppDbContext _context;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptNumberGenerator _receiptNumberGenerator;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<MarkDonationSucceededCommandHandler> _logger;

    public MarkDonationSucceededCommandHandler(
        IAppDbContext context,
        IUnitOfWork unitOfWork,
        IReceiptNumberGenerator receiptNumberGenerator,
        TimeProvider timeProvider,
        ILogger<MarkDonationSucceededCommandHandler> logger)
    {
        _context = context;
        _unitOfWork = unitOfWork;
        _receiptNumberGenerator = receiptNumberGenerator;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<Result<DonationDto>> Handle(
        MarkDonationSucceededCommand request,
        CancellationToken cancellationToken)
    {
        Error? failure = null;
        DonationDto? response = null;

        await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                // 1. Load fresh donation on every retry.
                var donation = await _context.Donations
                    .FirstOrDefaultAsync(
                        x => x.Id == request.DonationId,
                        ct);

                if (donation is null)
                {
                    failure = new Error(
                        "Donation.NotFound",
                        "The specified donation was not found.",
                        404);

                    return;
                }

                // 2. Only Pending donations can succeed.
                if (donation.Status != DonationStatus.Pending)
                {
                    failure = new Error(
                        "Donation.InvalidState",
                        "Only pending donations can be marked as succeeded.",
                        409);

                    return;
                }

                // 3. Load the campaign as a tracked entity.
                var campaign = await _context.Campaigns
                    .FirstOrDefaultAsync(
                        x => x.Id == donation.CampaignId,
                        ct);

                if (campaign is null)
                {
                    failure = new Error(
                        "Campaign.NotFound",
                        "The donation campaign was not found.",
                        404);

                    return;
                }

                var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

                // 4. Late payment handling.
                if (campaign.Status != CampaignStatus.Active ||
                    campaign.EndDate <= nowUtc)
                {
                    _logger.LogWarning(
                        "A donation payment was confirmed after campaign " +
                        "{CampaignId} became unavailable. Donation: {DonationId}",
                        campaign.Id,
                        donation.Id);
                }

                // 5. Generate unique receipt.
                var receiptNumber =
                    await _receiptNumberGenerator.GenerateAsync(
                        nowUtc.Year,
                        ct);

                // 6. Change donation status.
                donation.MarkSucceeded(
                    nowUtc,
                    receiptNumber);

                // 7. Update campaign through its domain method.
                campaign.RecordConfirmedDonation(
                    donation.Amount,
                    nowUtc);

                // 8. Prepare response.
                response = new DonationDto(
                    donation.Id,
                    donation.CampaignId,
                    donation.DonorUserId,
                    donation.Amount.Amount,
                    donation.Amount.Currency,
                    donation.Status.ToString(),
                    donation.CreatedAt,
                    donation.CompletedAt,
                    donation.ReceiptNumber,
                    campaign.TitleAr,
                    campaign.TitleEn);
            },
            cancellationToken);

        if (failure is not null)
            return Result<DonationDto>.Failure(failure);

        if (response is null)
        {
            return Result<DonationDto>.Failure(
                new Error(
                    "Donation.OperationFailed",
                    "The donation could not be completed.",
                    500));
        }

        return Result<DonationDto>.Success(response);
    }
}