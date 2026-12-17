using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public enum Specialties {
    boxing=1,
    yoga,
    crossfit,
     

    }

    public class Trainer :GymUser
    {
        public Specialties Specialties { get; set; }
        public ICollection<Session>? Sessions { get; set; } = new HashSet<Session>();


    }
}
