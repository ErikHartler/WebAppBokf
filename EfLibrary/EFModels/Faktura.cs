using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    [Index(nameof(Fakturanummer), IsUnique = true)]
    public partial class Faktura
    {
        public Faktura()
        {
            Betalnings = new HashSet<Betalning>();
            Fakturarads = new HashSet<Fakturarad>();
            Verifikations = new HashSet<Verifikation>();
        }
        [Display(Name = "Fakturanummer")]
        public int Fakturanummer { get; set; }
        [Display(Name = "Fakturadatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fakturadatum { get; set; }
        [Display(Name = "Förfallodatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Forfallodatum { get; set; }
        [Display(Name = "Utskriftsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]  
        public DateTime? Utskriftsdatum { get; set; }

        [Display(Name = "Kundnummer")]
        public int? Kundnummer { get; set; }
        [Display(Name = "Kundnamn")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Kundnamn { get; set; }
        [Display(Name = "Box")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Box { get; set; }
        [Display(Name = "Postnummer")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string Postnummer { get; set; }
        [Display(Name = "Ort")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Ort { get; set; }
        [Display(Name = "Belopp exkl. moms")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? BeloppExklMoms { get; set; }
        [Display(Name = "Moms kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? MomsKr { get; set; }
        [Display(Name = "Belopp inkl. moms kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? BeloppInklMomsKr { get; set; }
        [Display(Name = "Betalt kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? BetaltKr { get; set; }
        [Display(Name = "Betaldatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Betaldatum { get; set; }
        [Display(Name = "Vår referens")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string    VarReferens { get; set; }
        [Display(Name = "Er referens före namn")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string    ErRefForN { get; set; }
        [Display(Name = "Kommentar")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Kommentar { get; set; }
        [Display(Name = "Er referens efter namn")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string ErRefEfterN { get; set; }
        [Display(Name = "Villkor")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Villkor { get; set; }
        [Display(Name = "Momssats")]
        public double? Momssats { get; set; }
        [Display(Name = "Verifikationsnummer")]
        public double? VerNr { get; set; }
        [Display(Name = "Påminnelse 1")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Paminnelse1 { get; set; }
        [Display(Name = "Påminnelse 2")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Paminnelse2 { get; set; }
        [Display(Name = "Inkasso")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Inkasso { get; set; }
        [Display(Name = "Utestående fordran")]
        public decimal? UtestaendeFordr { get; set; }
        [Display(Name = "C/o-adress")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Coadress { get; set; }
        [Display(Name = "Land")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string Land { get; set; }
        [Display(Name = "Godkänd")]
        public bool Godkann { get; set; }

        [Display(Name = "Projekt")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string Projekt { get; set; }
        [Display(Name = "Projekt-id")]
        public int? ProjektId { get; set; }

#nullable enable
        public virtual Kund? KundnummerNavigation { get; set; }
#nullable restore
        public virtual Landskod LandNavigation { get; set; }
#nullable enable
        public virtual Projekt? ProjektNavigation { get; set; }
#nullable restore
        public virtual ICollection<Betalning> Betalnings { get; set; }
        public virtual ICollection<Fakturarad> Fakturarads { get; set; }
        public virtual ICollection<Verifikation> Verifikations { get; set; }
    }
}
