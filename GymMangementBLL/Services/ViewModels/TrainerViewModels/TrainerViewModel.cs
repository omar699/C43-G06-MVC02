using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;
using GymMangementDAL.Enum;

namespace GymMangementBLL.Services.ViewModels.TrainerViewModels
{
    public class TrainerViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Specialties { get; set; } = null!;
    }
}
