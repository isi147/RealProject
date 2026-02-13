using RealProject.Context;
using RealProject.Models;
using RealProject.Services;
using RealProject.UnitOfWork;

//BombaDbContext dbContext = new BombaDbContext();
//var group = new Group
//{
//    Name = "Group-2"
//};
//if (!dbContext.Groups.Any(g => g.Name == group.Name))
//    dbContext.Groups.Add(group);
//else
//{
//    throw new Exception("Group with the same name already exists.");
//}

//var student = new Student
//{
//    Name = "Student-2",
//    Surname = "Surname-2",
//    GroupId = 4
//};

//dbContext.Students.Add(student);


//dbContext.SaveChanges();


BombaDbContext dbContext = new BombaDbContext();
IUnitOfWork unitOfWork = new UnitOfWork(dbContext);
GroupService groupService = new GroupService(unitOfWork);
StudentService studentService = new StudentService(unitOfWork);

//var group = new Group
//{
//    Name = "Group-3"
//};
//groupService.Create(group);

//var student = new Student
//{
//    Name = "Student-3",
//    Surname = "Surname-3",
//    GroupId = 4
//};
//studentService.Create(student);

//var students = studentService.GetAll();
//foreach (var student in students)
//{
//    Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Surname: {student.Surname}, GroupId: {student.GroupId}");
//}
var sttudents = studentService.StudentInfoDtos();
foreach (var student in sttudents)
{
    Console.WriteLine($"Id: {student.Id}, Name: {student.Name}, Surname: {student.Surname}, GroupName: {student.GroupName}");
}
