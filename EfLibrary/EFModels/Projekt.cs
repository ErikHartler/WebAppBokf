using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = false)]
    public partial class Projekt
    {
        public Projekt()
        {
            Fakturas = new HashSet<Faktura>();
            ProjektAktivitets = new HashSet<ProjektAktivitet>();
        }

        [Display(Name = "Projektnummer")]
        public int Projektnr { get; set; }
        [Display(Name = "Kundnummer")]
        public int? Kundnr { get; set; }

        [Display(Name = "Vår referens")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string VarReferens { get; set; }
        [Display(Name = "Er referens")]
        public int? ErReferens { get; set; }

#nullable enable
        [Display(Name = "Startdatum")]
        public DateTime? StartFrom { get; set; }
        [Display(Name = "Kod")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string? Kod { get; set; }
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Beskrivning { get; set; }
        [Display(Name = "Projektledare")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? Projektledare { get; set; }
        [Display(Name = "Slutdatum")]
        public DateTime? TillOchMed { get; set; }
        [Display(Name = "Timpris")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? Timpris { get; set; }
#nullable enable
        public virtual Kund KundnrNavigation { get; set; }
        public virtual ICollection<Faktura> Fakturas { get; set; }
        public virtual ICollection<ProjektAktivitet> ProjektAktivitets { get; set; }
    }
}
