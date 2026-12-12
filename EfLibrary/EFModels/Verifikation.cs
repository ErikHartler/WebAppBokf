using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EfLibrary.EFModels
{
    [Index(nameof(Verifikationsnummer), nameof(Beskrivning), IsUnique = true)]
    public partial class Verifikation
    {
        public Verifikation()
        {
            LevFakturas = new HashSet<LevFaktura>();
            Momsperioders = new HashSet<Momsperioder>();
            Transaktions = new HashSet<Transaktion>();
        }

        [Display(Name = "Verifikationsnummer")]
        public int Verifikationsnummer { get; set; }
        [Display(Name = "Beskrivning")]
        [MaxLength(200)]
        [Column(TypeName = "varchar(200)")] public string Beskrivning { get; set; }
        [Display(Name = "Transaktionsdatum")]

        public DateTime  Transaktionsdatum { get; set; }


#nullable enable
        [Display(Name = "Debet kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? DebetKr { get; set; }
        [Display(Name = "Kredit kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? KreditKr { get; set; }
        [Display(Name = "Bokföringsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Bokforingsdatum { get; set; }
        [Display(Name = "Kundnummer")]
        public int? Kundnummer { get; set; }
        [Display(Name = "Fakturanummer")]
        public int? Fakturanr { get; set; }

        

        public virtual Faktura? FakturanrNavigation { get; set; }
        public virtual Kund? KundnummerNavigation { get; set; }

#nullable enable
        public virtual ICollection<LevFaktura> LevFakturas { get; set; }
        public virtual ICollection<Momsperioder> Momsperioders { get; set; }
        public virtual ICollection<Transaktion> Transaktions { get; set; }
    }
}
