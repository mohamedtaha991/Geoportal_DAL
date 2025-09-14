using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Attachementes_Type
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        [ForeignKey("Class")]
        public int Class_Id { get; set; }
        public Attachementes_Class? Class { get; set; }


    }
}
