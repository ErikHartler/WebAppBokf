using System;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    public partial class Betalning
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Transdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Transdatum { get; set; }
        [Display(Name = "Betalsätt")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")]
        public string Betalsatt { get; set; } = null!;
        [Display(Name = "Gironummer")]
        public int? Gironr { get; set; }
        [Display(Name = "Inbetalning")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? Inbetalning { get; set; }
        [Display(Name = "Utbetalning")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? Utbetalning { get; set; }
        [Display(Name = "Kundnummer")]
        public int Kundnr { get; set; }
        [Display(Name = "Kundfakturanummer")]
        public int? Kundfakturanr { get; set; }
        [Display(Name = "Leverantörsnummer")]
        public int? Leverantorsnr { get; set; }
        [Display(Name = "Leverantörsfakturanummer")]
        public int? Levfakturanr { get; set; }
        [Display(Name = "Registreringsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Registreringsdatum { get; set; }
        [Display(Name = "Registrerad av")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")]
        public string RegistreradAv { get; set; }

        public virtual Betalsatt BetalsattNavigation { get; set; } = null!;
        public virtual Kund KundnrNavigation { get; set; } = null!;
        public virtual Leverantor LeverantorsnrNavigation { get; set; }
#nullable enable
        public virtual Faktura?   KundfakturanrNavigation { get; set; }
        
        public virtual LevFaktura? LevfakturanrNavigation { get; set; }
#nullable enable
    }
}
