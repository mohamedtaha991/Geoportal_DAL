using System.ComponentModel.DataAnnotations;

namespace DAL
{
    public class Branche_Name
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Region_Id { get; set; }
    }
}
