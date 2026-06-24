using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata;

namespace Employee_Information_Web.Models
{
    public class Employee
    {
        [Key] public int Id { get; set; }
        [Required,MaxLength(20), Column(TypeName = "varchar(20)")] public string EmpNo { get; set; } = string.Empty;
        [Required, MaxLength(255), Column(TypeName = "varchar(255)")] public string EmpName { get; set; } = string.Empty;
        [Required, MaxLength(10), Column(TypeName = "varchar(10)")] public string EmpBday { get; set; } = string.Empty;
        [Required, MaxLength(6), Column(TypeName = "varchar(6)")] public string EmpGender { get; set; } = string.Empty;
        [Required, MaxLength(20), Column(TypeName = "varchar(20)")] public string EmpContact { get; set; } = string.Empty;
    }
}
