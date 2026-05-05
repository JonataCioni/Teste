using MediatR;

namespace Ambev.DeveloperEvaluation.Application.Sales.ListSales;

public record ListSalesCommand(int Page = 1, int PageSize = 10) : IRequest<ListSalesResult>;
