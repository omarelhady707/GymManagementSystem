using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.DTOS.Session
{
    public class SessionsDto
    {

        public int Id { get; set; }
        public string TrainerName { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }
        public string CategoryName { get; set; }
        public string DateDisplay => $"{StartDate:MMM,dd,yyyy}";
        public string TimeRange => $"{StartDate:hh,mm,ss} - {EndDate:hh,mm,ss}";
        public TimeSpan Duration => EndDate - StartDate;
        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                {
                    return "Up Comming";
                }
                else if (EndDate > DateTime.Now && StartDate < DateTime.Now)
                {
                    return "On going";
                }
                    return "Completed";
                
            }
        }
    }
}