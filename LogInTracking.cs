using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class LogInTracking
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string? FullName { get; set; }
        public string Status { get; set; }
        public DateTime LogInDate { get; set; }

    }
}
