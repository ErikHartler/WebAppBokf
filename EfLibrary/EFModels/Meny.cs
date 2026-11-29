using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Meny
    {
        public Meny()
        {
            Menyvals = new HashSet<Menyval>();
        }

        [Display(Name = "Meny")]
        public string Kod { get; set; } = null!;

#nullable enable
        [Display(Name = "Beskrivning")]
        public string? Beskrivning { get; set; }
        [Display(Name = "Presentationsordning")]
#nullable restore
        public int? Presentationsordning { get; set; }

        public virtual ICollection<Menyval> Menyvals { get; set; }
    }
}
