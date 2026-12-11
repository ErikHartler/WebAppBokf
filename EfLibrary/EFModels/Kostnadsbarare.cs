using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Kostnadsbarare
    {
        public Kostnadsbarare()
        {
            MallTransaktioners = new HashSet<MallTransaktioner>();
            Transaktions = new HashSet<Transaktion>();
        }

        [Display(Name = "Kostnadsbärare")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Id { get; set; } = null!;

#nullable enable
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Beskrivning { get; set; }
#nullable restore
        public virtual ICollection<MallTransaktioner> MallTransaktioners { get; set; }
        public virtual ICollection<Transaktion> Transaktions { get; set; }
    }
}
