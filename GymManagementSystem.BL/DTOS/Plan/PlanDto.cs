using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymManagementSystem.BLL.DTOS.Plan
{
    public class PlanDto
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Range(1, 3650)]
        public int Duration { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }
    }
}
