using AutoMapper;
using Ambev.DeveloperEvaluation.Application.Sales.ListSales;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.ListSales;

/// <summary>
/// Profile for mapping ListSales feature objects.
/// </summary>
public class ListSalesProfile : Profile
{
    public ListSalesProfile()
    {
        CreateMap<ListSalesResult, ListSalesResponse>();
        CreateMap<ListSalesSaleResult, ListSalesSaleResponse>();
        CreateMap<ListSalesSaleItemResult, ListSalesSaleItemResponse>();
    }
}
