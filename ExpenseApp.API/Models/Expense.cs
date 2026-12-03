namespace ExpenseApp.API.Models;

public class Expense : BaseEntity
{
    #region Properties
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public Guid CategoryId { get; set; }

    // Navigation property for the related Category
    public Category Category { get; set; } = new Category();
    #endregion
}
