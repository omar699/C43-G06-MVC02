using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Trainer GetByID(int id); 
        IEnumerable<Trainer> GetAll();
        int Add(Trainer member);
        int Update(Trainer member);
        int Delete(int id);
    }
}
