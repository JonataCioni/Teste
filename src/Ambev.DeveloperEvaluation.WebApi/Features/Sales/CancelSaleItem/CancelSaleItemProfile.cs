using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSaleItem;

/// <summary>
/// Profile for mapping CancelSaleItem feature objects.
/// </summary>
public class CancelSaleItemProfile : Profile
{
    public CancelSaleItemProfile()
    {
        CreateMap<CancelSaleItemRequest, CancelSaleItemCommand>()
            .ConstructUsing(request => new CancelSaleItemCommand(request.SaleId, request.ItemId));
        CreateMap<CancelSaleItemResult, CancelSaleItemResponse>();
        CreateMap<CancelSaleItemSaleItemResult, CancelSaleItemSaleItemResponse>();
    }
}
