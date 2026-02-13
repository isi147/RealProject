using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace RealProject.Models;


[Index(nameof(Name), IsUnique = true)]
public class Group:BaseEntity
{
    [Required(ErrorMessage = "Name boş ola bilməz")]
    [MaxLength(50, ErrorMessage = "Name maksimum 50 simvol ola bilər")]
    public string? Name { get; set; }
}
