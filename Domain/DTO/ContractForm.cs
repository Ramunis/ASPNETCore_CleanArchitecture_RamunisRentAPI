using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO
{
    public class ContractForm
    {
        public int Id { get; set; }

        public string Dat { get; set; }

        public int DistrictId { get; set; }

        public int ServicId { get; set; }

        public string Adres { get; set; }
        public int Sq { get; set; }

        public int level { get; set; }

        public int Term { get; set; }

        public int Price { get; set; }

        public string Img { get; set; }
    }
}
