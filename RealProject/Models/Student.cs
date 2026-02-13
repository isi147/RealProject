using System.ComponentModel.DataAnnotations;

namespace RealProject.Models;

public class Student:BaseEntity
{
    [Required(ErrorMessage = "Name boş ola bilməz")]
    [MaxLength(50, ErrorMessage = "Name maksimum 50 simvol ola bilər")]
    public string? Name { get; set; }
    [Required(ErrorMessage = "Name boş ola bilməz")]
    [MaxLength(50, ErrorMessage = "Name maksimum 50 simvol ola bilər")]
    public string? Surname { get; set; }
    public int GroupId { get; set; }
}
