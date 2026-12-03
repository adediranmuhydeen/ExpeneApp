using ExpenseApp.API.Utilities;

namespace ExpenseApp.API.Models;

public class Category : BaseEntity
{
    #region Properties
    public string Name { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; } = 0;
    public CategoryType CategoryType { get; set; }
    // Navigation property for the related Expenses
    public IEnumerable<Expense> Expenses { get; set; } = new List<Expense>();
    #endregion
}
