using System.ComponentModel.DataAnnotations;

namespace learn1.Models;

public class StudentModel
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
}
