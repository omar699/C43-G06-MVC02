using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entites;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangementDAL.Repositories.Classes
{
    internal class MemberShipRepository:IMemberShipRepository
    {
        private readonly GymDbContext _context;

        public MemberShipRepository(GymDbContext context)
        {
            _context = context;
        }

        public int Add(MemberShip memberShip)
        {
            _context.MemberShips.Add(memberShip);
            return _context.SaveChanges();
        }

        public int Delete(int memberId, int planId)
        {
            var memberShip = GetById(memberId, planId);
            if (memberShip is null)
                return 0;

            _context.MemberShips.Remove(memberShip);
            return _context.SaveChanges();
        }

        public IEnumerable<MemberShip> GetAll()
        {
            return _context.MemberShips
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .ToList();
        }

        public MemberShip? GetById(int memberId, int planId)
        {
            return _context.MemberShips
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .FirstOrDefault(ms => ms.MemberId == memberId && ms.PlanId == planId);
        }

        public int Update(MemberShip memberShip)
        {
            _context.MemberShips.Update(memberShip);
            return _context.SaveChanges();
        }
    }
}
