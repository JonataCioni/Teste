using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class SaleItem : BaseEntity
{
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public Guid ProductId { get; set; }
    public string ProductDescription { get; set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Discount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public bool IsCancelled { get; private set; }

    private SaleItem() { }

    public SaleItem(Guid productId, string productDescription, int quantity, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        ProductId = productId;
        ProductDescription = productDescription;
        Update(quantity, unitPrice, productDescription);
    }

    public void Update(int quantity, decimal unitPrice, string? productDescription = null)
    {
        if (quantity <= 0)
            throw new DomainException("Item quantity must be greater than zero.");

        if (quantity > 20)
            throw new DomainException("It is not possible to sell more than 20 identical items.");

        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero.");

        Quantity = quantity;
        UnitPrice = unitPrice;

        if (!string.IsNullOrWhiteSpace(productDescription))
            ProductDescription = productDescription;

        Discount = CalculateDiscount(quantity, unitPrice);
        TotalAmount = quantity * unitPrice - Discount;
    }

    public void Cancel()
    {
        IsCancelled = true;
        TotalAmount = 0;
        Discount = 0;
    }

    private static decimal CalculateDiscount(int quantity, decimal unitPrice)
    {
        var grossAmount = quantity * unitPrice;

        if (quantity >= 10 && quantity <= 20)
            return Math.Round(grossAmount * 0.20m, 2);

        if (quantity >= 4)
            return Math.Round(grossAmount * 0.10m, 2);

        return 0;
    }
}
