using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entites;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangementDAL.Repositories.Classes
{
    internal class PlanRepository : IPlanRepository
    {

        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public int Add(Plan plan)
        {
            _context.Plans.Add(plan);
            return _context.SaveChanges();
        }

        public int Delete(int id)
        {
            var plan = GetById(id);
            if (plan is null)
                return 0;

            _context.Plans.Remove(plan);
            return _context.SaveChanges();
        }

        public IEnumerable<Plan> GetAll()
        {
            return _context.Plans.ToList();
                          
        }

        public Plan? GetById(int id)
        {
            return _context.Plans.Find(id);
                            
        }

        public int Update(Plan plan)
        {
            _context.Plans.Update(plan);
            return _context.SaveChanges();
        }
    }
}
