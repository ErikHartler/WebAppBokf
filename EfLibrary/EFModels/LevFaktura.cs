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
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fakturadatum { get; set; }
        [Display(Name = "Förfallodatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Forfallodatum { get; set; }
        [Display(Name = "Utskriftsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Utskriftsdatum { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        [Display(Name = "Leverantörsnummer")]
        public int? Leverantörsnummer { get; set; }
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
