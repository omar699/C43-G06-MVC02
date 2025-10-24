using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        ISessionRepoistory SessionRepoistory { get; }
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity ,new();
        int saveChanges();
        
    }
}
