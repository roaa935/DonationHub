using DonationHub.Application.Common.Pagination;
using DonationHub.Application.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Donations.GetAllDonations;

public class GetAllDonationsQueryHandler
    : IRequestHandler<
        GetAllDonationsQuery,
        PagedList<DonationDto>>
{
    private readonly IAppDbContext _context;

    public GetAllDonationsQueryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedList<DonationDto>> Handle(
        GetAllDonationsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.Donations.AsNoTracking();

        if (request.Status.HasValue)
        {
            query = query.Where(
                x => x.Status == request.Status.Value);
        }

        if (request.CampaignId.HasValue)
        {
            query = query.Where(
                x => x.CampaignId == request.CampaignId.Value);
        }

        if (request.DonorId.HasValue)
        {
            query = query.Where(
                x => x.DonorUserId == request.DonorId.Value);
        }

        if (request.From.HasValue)
        {
            query = query.Where(
                x => x.CreatedAt >= request.From.Value);
        }

        if (request.To.HasValue)
        {
            query = query.Where(
                x => x.CreatedAt <= request.To.Value);
        }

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