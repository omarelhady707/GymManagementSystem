using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GymManagementSystem.DAL.Models
{
    public class Session :BaseEntity
    {
        public string Description { get; set; } 
        public int Capacity { get; set; } 
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        public ICollection<Booking>? Bookings { get; set; } = new HashSet<Booking>();
        public Trainer Trainer { get; set; }
        public int TrainerId { get; set; }
        public Category Category { get; set; }
        public int CategoryId { get; set; }

    }
}
