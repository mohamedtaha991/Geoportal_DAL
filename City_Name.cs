using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class City_Name
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Region_ID { get; set; }
    }
}
