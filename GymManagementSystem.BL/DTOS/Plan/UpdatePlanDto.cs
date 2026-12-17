using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.DTOS.Plan
{
    public class UpdatePlanDto
    {

        [Range(1, 3650)]
        public int Duration { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

    }
}
