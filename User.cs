using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Name { get; set; }
        [ForeignKey("Role")]
        public int RoleId { get; set; }
        [ForeignKey("Branche_Name")]
        public int? Branch_Id { get; set; }
        public bool isLocked { get; set; }

 
        public Role? Role { get; set; }
        public Branche_Name? Branche_Name { get; set; }
        public DateTime? LastChanged { get; set; }

    }
}
