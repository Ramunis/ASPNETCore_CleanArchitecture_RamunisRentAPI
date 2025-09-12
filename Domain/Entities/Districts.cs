using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Districts
    {
        public int Id { get; set; }
        public string District { get; set; }
        public List<Contracts> Contracts { get; set; } = new();
    }
}
