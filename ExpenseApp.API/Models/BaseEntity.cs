using System.ComponentModel.DataAnnotations;

namespace ExpenseApp.API.Models;

public abstract class BaseEntity
{

    #region Properties
    [Key]
    public Guid Id { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public bool IsDeleted { get; set; }
    #endregion

}
