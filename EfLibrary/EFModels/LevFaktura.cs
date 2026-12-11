using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(LevFakturanummer), IsUnique = true)]
    public partial class LevFaktura
    {
        public LevFaktura()
        {
            Betalnings = new HashSet<Betalning>();
            LevFakturaRads = new HashSet<LevFakturaRad>();
        }

        [Display(Name = "Leverantörsfakturanummer")]
        public int LevFakturanummer { get; set; }
        [Display(Name = "Fakturadatum")]
        public DateTime? Fakturadatum { get; set; }
        [Display(Name = "Förfallodatum")]
        public DateTime? Forfallodatum { get; set; }
        [Display(Name = "Utskriftsdatum")]
        public DateTime? Utskriftsdatum { get; set; }
        [Display(Name = "Leverantörsnummer")]
        public int? Leverantörsnummer { get; set; }
        [Display(Name = "Belopp exkl. moms")]
        public decimal? BeloppExklMoms { get; set; }
        [Display(Name = "Moms kr")]
        public decimal? MomsKr { get; set; }
        [Display(Name = "Belopp inkl. moms kr")]
        public decimal? BeloppInklMomsKr { get; set; }
        [Display(Name = "Betalt kr")]
        public decimal? BetaltKr { get; set; }
        [Display(Name = "Betaldatum")]
        public DateTime? Betaldatum { get; set; }
        [Display(Name = "Vår referens")]

#nullable enable
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? VarReferens { get; set; }
        [Display(Name = "Er referens före namn")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? ErRefForN { get; set; }
        [Display(Name = "Kommentar")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Kommentar { get; set; }
        [Display(Name = "Er referens efter namn")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? ErRefEfterN { get; set; }
        [Display(Name = "Villkor")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Villkor { get; set; }
        [Display(Name = "Momssats")]
        public double? Momssats { get; set; }
        [Display(Name = "Verifikationsnummer")]
        public int? VerNr { get; set; }
#nullable restore
        [Display(Name = "Godkänd?")]
        public bool Godkann { get; set; }

#nullable enable
        public virtual Verifikation? VerNrNavigation { get; set; }
#nullable restore
        public virtual ICollection<Betalning> Betalnings { get; set; }
        public virtual ICollection<LevFakturaRad> LevFakturaRads { get; set; }
    }
}
