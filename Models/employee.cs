using System.ComponentModel.DataAnnotations;

namespace WebApplication8.Models
{
    public class employee
    {
       
        
            [Key]
            public int EmpId { get; set; }
            public string Name { get; set; }
            public decimal Salary { get; set; }
            public int DeptId { get; set; }
        }

    }

