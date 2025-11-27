using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace FDMC.Models
{
    public class Cat 
    {
        public int Id { get; set; }
        [Required, MinLength(3)]
        public string? Name { get; set; }

        [Range(0, 40)]
        public decimal Age { get; set; }

        [Required, MinLength(3)]
        public string? Breed { get; set; }

        public string? ImageUrl { get; set; }

    }
}
