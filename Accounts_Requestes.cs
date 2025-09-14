using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Accounts_Requestes
    {
        [Key]
        public int Id { get; set; }
        public DateTime Request_Date{ get; set; }

        public string  User_FullName { get; set; }

        public string User_Name { get; set; }

        public string? User_Egency { get; set; }
        public string? User_public_Departement { get; set; }
        public string? User_Departement { get; set; }
        public string? Position { get; set; }
        public string? User_Resonse { get; set; }
        public bool?  undersecretary_Decision { get; set; }
        public DateTime? undersecretary_Decision_Date { get; set; }
        public bool? Manager_Decision { get; set; }
        public DateTime? Manager_Decision_Date { get; set; }
    }
}
