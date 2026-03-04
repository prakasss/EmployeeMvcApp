using System.ComponentModel.DataAnnotations;

namespace EmployeeMvcApp.Models
{
  public class Employee
  {
    public int Id { get; set; }


    [Required]
    [StringLength(100)]
    public string? Name { get; set; }
    public string? Department { get; set; }

    [Range(10000, 1000000)]
    public decimal Salary { get; set; }

    public DateTime JoiningDate { get; set; }
  }
}