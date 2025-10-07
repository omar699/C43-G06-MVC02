using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Enum;

namespace GymMangementDAL.Entites
{
    public class Trainer:GymUser
    {
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = null!;
    }
}
