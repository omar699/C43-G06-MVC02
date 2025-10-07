using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Enum;

namespace GymMangementDAL.Entites
{
    
    public class Member :GymUser
    {
        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; } = null!;
        public ICollection<MemberShip> MembersPlan { get; set; } 
        public ICollection<Booking> MembersSession { get; set; } 
    }
}
