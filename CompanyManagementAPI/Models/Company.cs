using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CompanyManagementAPI.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
