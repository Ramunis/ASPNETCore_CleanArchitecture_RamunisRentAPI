using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Servics
    {
        public int Id { get; set; }
        public string Servic { get; set; }

        public List<Contracts> Contracts { get; set; } = new();
    }
}
