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
    public class BookingRepository : IBookingRepository
    {
        private readonly GymDbContext _context;

        public BookingRepository(GymDbContext context)
        {
            _context = context;
        }
        public int Add(Booking booking)
        {
            _context.Bookings.Add(booking);
            return _context.SaveChanges();
        }

        public int Delete(int memberId, int sessionId)
        {
            var booking = GetByID(memberId, sessionId);
            if (booking is null)
                return 0;
            _context.Bookings.Remove(booking);
            return _context.SaveChanges();

        }

       

        public IEnumerable<Booking> GetAll()
        {
            return _context.Bookings
                        .Include(b => b.Member)
                        .Include(b => b.Session)
                        .ToList();
        }

        public Booking? GetByID(int memberId, int sessionId)
        {
            return _context.Bookings
                    .Include(b => b.Member)
                    .Include(b => b.Session)
                    .FirstOrDefault(b => b.MemberId == memberId && b.SessionId == sessionId);
        }

        public int Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            return _context.SaveChanges();
        }
    }
}
