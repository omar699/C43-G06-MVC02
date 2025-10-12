using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IMemberRepository :IGenericRepository<Member>
    {
        
        IEnumerable<Session> GetAllSession(int memberId);
        
    }
}
