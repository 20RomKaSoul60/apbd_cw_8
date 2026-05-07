using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APBD8.Enitties;

public class Project
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    [Column(TypeName = "decimal(10,2)")]
    public decimal Budget { get; set; }


    public ICollection<UserProjects> UserProjects { get; set; } = [];
}