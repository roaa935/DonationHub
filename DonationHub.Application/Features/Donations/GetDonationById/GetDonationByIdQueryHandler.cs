using DonationHub.Application.Common.Results;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Donations.GetDonationById;

public class GetDonationByIdQueryHandler
    : IRequestHandler<
        GetDonationByIdQuery,
        Result<DonationDto>>
{
    private readonly IAppDbContext _context;

    public GetDonationByIdQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<DonationDto>> Handle(
        GetDonationByIdQuery request,
        CancellationToken cancellationToken)
    {
        var donation = await _context.Donations
            .AsNoTracking()
            .Where(x => x.Id == request.DonationId)
            .Select(x => new
            {
                Donation = x,
                CampaignTitleAr = x.Campaign.TitleAr,
                CampaignTitleEn = x.Campaign.TitleEn
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (donation is null ||
            (!request.IsAdmin &&
             donation.Donation.DonorUserId != request.CurrentUserId))
        {
            return Result<DonationDto>.Failure(
                new Error(
                    "Donation.NotFound",
                    "The specified donation was not found.",
                    404));
        }

        var entity = donation.Donation;

        var dto = new DonationDto(
            entity.Id,
            entity.CampaignId,
            entity.DonorUserId,
            entity.Amount.Amount,
            entity.Amount.Currency,
            entity.Status.ToString(),
            entity.CreatedAt,
            entity.CompletedAt,
            entity.ReceiptNumber,
            donation.CampaignTitleAr,
            donation.CampaignTitleEn);

        return Result<DonationDto>.Success(dto);
    }
}