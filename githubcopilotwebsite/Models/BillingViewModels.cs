namespace githubcopilotwebsite.Models;

public sealed class BillingViewModel
{
    public IReadOnlyList<Invoice> Invoices { get; init; } = Array.Empty<Invoice>();
    public string? Search { get; init; }
    public PaymentStatus? Status { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 8;
    public int TotalPages { get; init; }
    public int TotalInvoices { get; init; }
    public decimal TotalInvoiced { get; init; }
    public decimal TotalPayments { get; init; }
    public decimal PendingPayments { get; init; }
    public decimal TotalOutstanding { get; init; }
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
