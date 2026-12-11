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
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Kod { get; set; } = null!;

#nullable enable
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Beskrivning { get; set; }
        [Display(Name = "Presentationsordning")]
#nullable restore
        public int? Presentationsordning { get; set; }

        public virtual ICollection<Menyval> Menyvals { get; set; }
    }
}
