namespace LifeDeadlineBoard.Models;

public sealed class DeadlineItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "支払い";
    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public decimal? Amount { get; set; }
    public string Memo { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public bool RepeatMonthly { get; set; }
}
