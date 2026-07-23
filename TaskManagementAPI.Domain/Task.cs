using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TaskManagementAPI.Domain;

[Table("Tasks")]
public class Task
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("status")]
    public string Status { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    [Column("priority")]
    public string Priority { get; set; } = string.Empty;
}

public enum Status
{
    NotStarted,
    InProgress,
    Completed
}

public enum Priority
{
    Low,
    Medium,
    High
}

