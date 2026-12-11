using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Kundnamn), IsUnique = true)]
    public partial class Kund
    {
        public Kund()
        {
            Betalnings = new HashSet<Betalning>();
            Fakturas = new HashSet<Faktura>();
            KontaktpersonKunds = new HashSet<KontaktpersonKund>();
            Projekts = new HashSet<Projekt>();
            Verifikations = new HashSet<Verifikation>();
        }

        [Display(Name = "Kundnummer")]
        public int Kundnummer { get; set; }
        [Display(Name = "Kundnamn")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Kundnamn { get; set; }
        [Display(Name = "Box")]
#nullable enable
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Box { get; set; }
        [Display(Name = "Postnummer")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Postnummer { get; set; }
        [Display(Name = "Ort")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Ort { get; set; }
        [Display(Name = "Kontaktperson förnamn")]
        [MaxLength(30)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(30)")] public string? KontPersFornamn { get; set; }
        [Display(Name = "Kontaktperson efternamn")]
        [MaxLength(30)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(30)")] public string? KontPersEfternamn { get; set; }
        [Display(Name = "Förfallodagar")]
        public int? Forfallodagar { get; set; }
        [Display(Name = "Telefon")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Telefon { get; set; }
        [Display(Name = "Telefax")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Telefax { get; set; }
        [Display(Name = "Kommentar")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Kommentar { get; set; }
        [Display(Name = "Villkor")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Villkor { get; set; }
        [Display(Name = "Ingående kredit")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? Ibkredit { get; set; }
        [Display(Name = "Landskod")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string? Landskod { get; set; }

        public virtual Landskod? LandskodNavigation { get; set; }

#nullable restore
        public virtual ICollection<Betalning> Betalnings { get; set; }
        public virtual ICollection<Faktura> Fakturas { get; set; }
        public virtual ICollection<KontaktpersonKund> KontaktpersonKunds { get; set; }
        public virtual ICollection<Projekt> Projekts { get; set; }
        public virtual ICollection<Verifikation> Verifikations { get; set; }
    }
}
