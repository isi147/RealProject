namespace RealProject.Models;

public class Teacher:BaseEntity
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public int GroupId { get; set; }
}
