using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {
        IEnumerable<MemberShip> GetAll();
        MemberShip? GetById(int memberId, int planId);
        int Add(MemberShip memberShip);
        int Update(MemberShip memberShip);
        int Delete(int memberId, int planId);
    }
}
