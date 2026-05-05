using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Events;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

/// <summary>
/// Handler for processing UpdateSaleCommand requests.
/// </summary>
public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateSaleHandler> _logger;

    public UpdateSaleHandler(ISaleRepository saleRepository, IMapper mapper, ILogger<UpdateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {request.Id} not found");

        sale.SaleNumber = request.SaleNumber;
        sale.SaleDate = request.SaleDate;
        sale.CustomerId = request.CustomerId;
        sale.CustomerName = request.CustomerName;
        sale.BranchId = request.BranchId;
        sale.BranchName = request.BranchName;
        sale.UpdatedAt = DateTime.UtcNow;

        foreach (var item in request.Items)
        {
            if (item.Id.HasValue && sale.Items.Any(i => i.Id == item.Id.Value))
                sale.UpdateItem(item.Id.Value, item.ProductId, item.ProductDescription, item.Quantity, item.UnitPrice);
            else
                sale.AddItem(item.ProductId, item.ProductDescription, item.Quantity, item.UnitPrice);
        }

        sale.RecalculateTotal();
        var updatedSale = await _saleRepository.UpdateAsync(sale, cancellationToken);

        var saleModifiedEvent = new SaleModifiedEvent(updatedSale);

        // Event requested by the challenge document. This prototype logs the event instead of publishing to a broker.
        _logger.LogInformation("SaleModified event: SaleId={SaleId}, SaleNumber={SaleNumber}", saleModifiedEvent.Sale.Id, saleModifiedEvent.Sale.SaleNumber);

        return _mapper.Map<UpdateSaleResult>(updatedSale);
    }
}
