using System;
using System.ComponentModel.DataAnnotations;

namespace NightClub.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Номер столика")]
        public int TableNumber { get; set; }

        [Required]
        [Display(Name = "Email пользователя")]
        public string UserEmail { get; set; }

        [Display(Name = "Дата и время брони")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
