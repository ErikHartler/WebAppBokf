using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Enhet
    {
        public Enhet()
        {
            Fakturarads = new HashSet<Fakturarad>();
            LevFakturaRads = new HashSet<LevFakturaRad>();
            Produkts = new HashSet<Produkt>();
        }

        [Display(Name = "Kod")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Kod { get; set; } = null!;
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Beskrivning { get; set; }

        public virtual ICollection<Fakturarad> Fakturarads { get; set; }
        public virtual ICollection<LevFakturaRad> LevFakturaRads { get; set; }
        public virtual ICollection<Produkt> Produkts { get; set; }

    }
}
