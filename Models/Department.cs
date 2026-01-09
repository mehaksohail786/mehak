using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }

    }
}
