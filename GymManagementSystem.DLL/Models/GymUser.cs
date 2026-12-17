using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GymManagementSystem.DAL.Models
{
    public abstract class GymUser :BaseEntity
    {
      public string Name { get; set; }
      public string Email { get; set; }
      public string Phone { get; set; }
      public DateOnly DoB { get; set; }
      public Gender Gender { get; set; }
      public Address Address { get; set; }    

    }
}
