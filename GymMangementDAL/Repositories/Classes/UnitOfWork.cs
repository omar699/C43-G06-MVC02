using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entites;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementDAL.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _context;
        private readonly Dictionary<string, object> repositories= new Dictionary<string, object>();
        public UnitOfWork(GymDbContext context, ISessionRepoistory sessionRepoistory)
        {
            _context = context;
            SessionRepoistory = sessionRepoistory;
        }

        public ISessionRepoistory SessionRepoistory { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            var entityName = typeof(TEntity).Name;
            if (repositories.TryGetValue(entityName, out object? value))
                return (IGenericRepository<TEntity>)value;

            var repository=new GenericRepository<TEntity>(_context);
            repositories.Add(entityName, repository);
            return repository;
        }

        public int saveChanges()
        {
            return _context.SaveChanges();
        }
    }
}
