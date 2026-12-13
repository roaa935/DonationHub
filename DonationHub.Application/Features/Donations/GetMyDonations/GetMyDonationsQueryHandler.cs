using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Donations.GetMyDonations;

public class GetMyDonationsQueryHandler
    : IRequestHandler<
        GetMyDonationsQuery,
        PagedList<DonationDto>>
{
    private readonly IAppDbContext _context;

    public GetMyDonationsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<DonationDto>> Handle(
        GetMyDonationsQuery request,
        CancellationToken cancellationToken)
    {
        var language = CampaignLanguage.Normalize(request.Language);

        var query = _context.Donations
            .AsNoTracking()
            .Where(x => x.DonorUserId == request.DonorUserId);

        var projectedQuery = query
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Select(x => new DonationDto(
                x.Id,
                x.CampaignId,
                x.DonorUserId,
                x.Amount.Amount,
                x.Amount.Currency,
                x.Status.ToString(),
                x.CreatedAt,
                x.CompletedAt,
                x.ReceiptNumber,
                x.Campaign.TitleAr,
                x.Campaign.TitleEn
            ));

        return await projectedQuery.ToPagedListAsync(
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}