namespace githubcopilotwebsite.Models;

public sealed class PharmacyInventoryViewModel
{
    public IReadOnlyList<Medicine> Medicines { get; init; } = Array.Empty<Medicine>();
    public IReadOnlyList<string> Categories { get; init; } = Array.Empty<string>();
    public string? Search { get; init; }
    public string? Category { get; init; }
    public int TotalMedicines { get; init; }
    public int InStockCount { get; init; }
    public int LowStockCount { get; init; }
    public decimal TotalStockValue { get; init; }
}
