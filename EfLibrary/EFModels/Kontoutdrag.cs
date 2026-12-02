using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfLibrary.EFModels
{
    public partial class Kontoutdrag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "Kundnummer")]
        public int? Kundnummer { get; set; }
       
        [Display(Name = "Frånkontonummer")]
        public string Frankontonummer { get; set; }
#nullable enable
        [Display(Name = "Landskod")]
        public string? Landskod { get; set; }
#nullable restore
        [Display(Name = "Bokföringsdatum")]
        public DateTime Bokforingsdatum { get; set; }
        [Display(Name = "Transaktionsdatum")]
        public DateTime Transaktionsdatum { get; set; }
        [Display(Name = "Valuteringsdatum")]
        public DateTime Valuteringsdatum { get; set; }
#nullable enable
        [Display(Name = "Referens")]
        public string? Referens { get; set; }
#nullable restore
        [Display(Name = "Valuta")]
        public string Valuta { get; set; }
#nullable enable
        [Display(Name = "Valuta")]
        public string? ValutaKod { get; set; }
#nullable restore
        [Display(Name = "Belopp")]
        public decimal Belopp { get; set; }
        [Display(Name = "Tecken belopp")]
        public string TeckenBelopp { get; set; }
        [Display(Name = "Ursprunglig valuta")]
        public string UrsprungligValuta { get; set; }
        [Display(Name = "Ursprungligt belopp")]
        public decimal UrsprungligtBelopp { get; set; }
        [Display(Name = "Mottagande kontonummer")]
        public string MottagandeKontonummer { get; set; }
        [Display(Name = "Egen referens ID")]
        public string EgenReferensId { get; set; }
        [Display(Name = "Egen referens")]
        public string EgenReferens { get; set; }
        [Display(Name = "Transaktionskod")]
        public string Transaktionskod { get; set; }
        [Display(Name = "Transaktionskodtext")]
        public string Transaktionskodtext { get; set; }
        [Display(Name = "Transaktionstext")]
        public string Transaktionstext { get; set; }
        [Display(Name = "Händelsetext")]
        public string Handelsetext { get; set; }
        [Display(Name = "Saldo")]
        public decimal Saldo { get; set; }
        [Display(Name = "Tecken saldo")]
        public string TeckenSaldo { get; set; }
        [Display(Name = "Bankgironummer")]
        public string Bankgironummer { get; set; }

#nullable enable
        [ForeignKey(nameof(Kundnummer))]
        public virtual Kund? KundnummerNavigation { get; set; }

        [ForeignKey(nameof(Frankontonummer))]
        public virtual Konto? FrankontonummerNavigation { get; set; }

        [ForeignKey(nameof(Landskod))]
        public virtual Landskod? LandskodNavigation { get; set; }

        [ForeignKey(nameof(ValutaKod))]
        public virtual Valuta? ValutaNavigation { get; set; }
#nullable restore
    }
}
