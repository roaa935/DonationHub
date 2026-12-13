using DonationHub.Application.Common.Results;
using DonationHub.Application.Options;
using DonationHub.Application.Persistence;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Options;

namespace DonationHub.Application.Features.Donations.CreateDonation;

public class CreateDonationCommandHandler
    : IRequestHandler<CreateDonationCommand, Result<DonationDto>>
{
    private readonly IGenericRepository<Campaign> _campaignRepository;
    private readonly IGenericRepository<Donation> _donationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly DonationOptions _donationOptions;

    public CreateDonationCommandHandler(
        IGenericRepository<Campaign> campaignRepository,
        IGenericRepository<Donation> donationRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        IOptions<DonationOptions> donationOptions)
    {
        _campaignRepository = campaignRepository;
        _donationRepository = donationRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _donationOptions = donationOptions.Value;
    }

    public async Task<Result<DonationDto>> Handle(
        CreateDonationCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get campaign
        var campaign = await _campaignRepository.GetByIdAsync(
            request.CampaignId,
            cancellationToken);

        if (campaign is null)
        {
            return Result<DonationDto>.Failure(
                new Error(
                    "Campaign.NotFound",
                    "The specified campaign was not found.",
                    404));
        }

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;

        // 2. Check campaign availability
        try
        {
            campaign.EnsureCanAcceptDonation(nowUtc);
        }
        catch (InvalidOperationException)
        {
            return Result<DonationDto>.Failure(
                new Error(
                    "Campaign.NotActive",
                    "The campaign is not accepting donations.",
                    409));
        }

        // 3. Validate donation amount using DonationOptions
        if (request.Amount < _donationOptions.MinAmount ||
            request.Amount > _donationOptions.MaxAmount)
        {
            return Result<DonationDto>.Failure(
                new Error(
                    "Donation.AmountOutOfRange",
                    $"Donation amount must be between " +
                    $"{_donationOptions.MinAmount} and " +
                    $"{_donationOptions.MaxAmount}.",
                    422));
        }

        // 4. Create Money using the campaign currency
        var amount = Money.Create(
            request.Amount,
            campaign.GoalAmount.Currency);

        // 5. Create Donation entity
        var donation = Donation.Create(
            request.CampaignId,
            request.DonorUserId,
            amount,
            _donationOptions.MinAmount,
            _donationOptions.MaxAmount,
            nowUtc);

        // 6. Save
        await _donationRepository.AddAsync(
            donation,
            cancellationToken);

        await _unitOfWork.CompleteAsync(cancellationToken);

        // 7. Return response
        var dto = new DonationDto(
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

        return Result<DonationDto>.Success(dto);
    }
}