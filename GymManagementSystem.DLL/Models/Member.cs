using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class Member :GymUser
    {
        public string? Photo { get; set; } = default;
        public int HealthRecordId {  get; set; }
        public HealthRecord HealthRecord { get; set; }   
        public ICollection<Booking>? Bookings { get; set; } = new HashSet<Booking>();
        public ICollection<MemberShip>? MemberShips { get; set; } = new HashSet<MemberShip>();


    }
}
