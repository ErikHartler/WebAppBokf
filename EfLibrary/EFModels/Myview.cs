using System;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    public partial class Myview
    {
        [Display(Name = "Verifikation")]
        public int Verifikation { get; set; }
        [Display(Name = "Beskrivning")]
        [MaxLength(200)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(200)")] public string Beskrivning { get; set; }
        [Display(Name = "Transaktionsdatum")]
        public DateTime? Transaktionsdatum { get; set; }
        [Display(Name = "Debet kr")]
        public decimal? DebetKr { get; set; }
        [Display(Name = "Kredit kr")]
        public decimal? KreditKr { get; set; }
        [Display(Name = "Bokföringsdatum")]
        public DateTime? Bokforingsdatum { get; set; }
        [Display(Name = "Kundnummer")]
        public int? Kundnummer { get; set; }
        [Display(Name = "Fakturanummer")]
        public int? Fakturanr { get; set; }
    }
}
