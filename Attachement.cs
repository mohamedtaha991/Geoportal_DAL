using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Attachement
    {
        [Key]
        public int Id { get; set; }
        public string FileName { get; set; }
        public string? Name { get; set; }

  

        public int Asset_Id { get; set; }
        [ForeignKey("Type")]
        public int Type_Id { get; set; }
        public string? Note { get; set; }

        public Attachementes_Type Type { get; set; }
    }
}
