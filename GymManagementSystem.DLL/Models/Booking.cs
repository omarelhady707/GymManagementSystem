using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Booking :BaseEntity
    {
        public int MemberId { get; set; }
        public int SessionId { get; set; }
        public Session Session { get; set; }
        public Member Member { get; set; }
        public bool IsAttended { get; set; }

    }
}
