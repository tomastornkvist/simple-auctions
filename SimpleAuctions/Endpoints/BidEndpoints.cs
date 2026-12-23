using SimpleAuctions.DTOs;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.Endpoints;

public static class BidEndpoints
{
    public static void MapBidEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions/{id:int}/bids");

        group.MapGet("", GetBidsByAuctionIdAsync);
        group.MapPost("", CreateBidAsync);
    }

    public static async Task<IResult> GetBidsByAuctionIdAsync(int id, AuctionRepository auctions, BidRepository bids)
    {
        if (await auctions.GetById(id) is null)
            return Results.NotFound();

        return Results.Ok(await bids.GetByAuction(id));
    }

    public static async Task<IResult> CreateBidAsync(int id, CreateBidDto data, HttpContext context, BidRepository repository)
    {
        int? buyerId = context.Session.GetInt32("UserId");

        if (buyerId is null)
            return Results.Unauthorized();

        var result = await repository.Create(id, data.Amount, buyerId.Value);

        if (!result.Found)
            return Results.NotFound();

        if (result.Error is not null)
            return Results.BadRequest(new { message = result.Error });

        return Results.Created($"/api/auctions/{id}/bids", result.Bid);
    }
}
