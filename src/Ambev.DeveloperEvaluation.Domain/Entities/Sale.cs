using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

public class Sale : BaseEntity
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }

    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;

    public decimal TotalAmount { get; private set; }
    public SaleStatus Status { get; private set; } = SaleStatus.Active;
    public bool IsCancelled => Status == SaleStatus.Cancelled;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<SaleItem> Items { get; private set; } = new List<SaleItem>();

    public Sale()
    {
        CreatedAt = DateTime.UtcNow;
        SaleDate = DateTime.UtcNow;
    }

    public void AddItem(Guid productId, string productDescription, int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();

        if (Items.Any(i => i.ProductId == productId && !i.IsCancelled))
            throw new DomainException("This product already exists in the sale. Update the existing item quantity instead.");

        Items.Add(new SaleItem(productId, productDescription, quantity, unitPrice));
        RecalculateTotal();
    }

    public void UpdateItem(Guid itemId, Guid productId, string productDescription, int quantity, decimal unitPrice)
    {
        EnsureNotCancelled();

        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            throw new DomainException("Sale item not found.");

        item.ProductId = productId;
        item.Update(quantity, unitPrice, productDescription);
        UpdatedAt = DateTime.UtcNow;
        RecalculateTotal();
    }

    public void Cancel()
    {
        Status = SaleStatus.Cancelled;
        foreach (var item in Items)
            item.Cancel();

        UpdatedAt = DateTime.UtcNow;
        RecalculateTotal();
    }

    public void CancelItem(Guid itemId)
    {
        EnsureNotCancelled();

        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
            throw new DomainException("Sale item not found.");

        item.Cancel();
        UpdatedAt = DateTime.UtcNow;
        RecalculateTotal();
    }

    public void RecalculateTotal()
    {
        TotalAmount = Items.Where(i => !i.IsCancelled).Sum(i => i.TotalAmount);
    }

    private void EnsureNotCancelled()
    {
        if (IsCancelled)
            throw new DomainException("Cancelled sales cannot be changed.");
    }
}
