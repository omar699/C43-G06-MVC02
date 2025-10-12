using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementBLL.Services.ViewModels.TrainerViewModels;
using GymMangementDAL.Entites;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymMangementBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel model);
        TrainerDeatailsViewModel? GetTrainerDetails(int trainerId);
        bool UpdateTrainerData(int trainerid, TrainerToUpdateViewModel model);
        bool RemoveTrainer(int trainerid);
    }
}
