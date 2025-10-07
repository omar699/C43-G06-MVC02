using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Entites
{
    public class Booking:BaseEntity
    {
        public bool IsAttend { get; set; }
        public int BookingDays { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int SessionId { get; set; }
        public Session Session { get; set; }

    }
}
