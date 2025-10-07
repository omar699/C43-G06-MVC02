using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Entites
{
    [Table("Memebers")]
    public class HealthRecord : BaseEntity
    {
        public decimal Height { get; set; }
        public decimal Width { get; set; }
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; } 


    }
}
