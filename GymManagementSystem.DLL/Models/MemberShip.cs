using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.DAL.Models
{
    public class MemberShip :BaseEntity
    {
        public int PlanId { get; set; }
        public int MemberId { get; set; }
       public DateTime EndDate {  get; set; }
       public Plan Plan { get; set; }
       public  Member Member{ get; set; }
    }
}
