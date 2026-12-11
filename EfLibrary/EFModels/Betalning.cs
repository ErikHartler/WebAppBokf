using System;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    public partial class Betalning
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Transdatum")]
        public DateTime? Transdatum { get; set; }
        [Display(Name = "Betalsätt")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")]
        public string Betalsatt { get; set; } = null!;
        [Display(Name = "Gironummer")]
        public int? Gironr { get; set; }
        [Display(Name = "Inbetalning")]
        public decimal? Inbetalning { get; set; }
        [Display(Name = "Utbetalning")]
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
