using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Produkt
    {
        [Display(Name = "Produkt/tjänst")]
        public string ProduktTjanst { get; set; } = null!;
        [Display(Name = "Beskrivning")]
        public string Beskrivning { get; set; }
        [Display(Name = "Enhet")]
        public string Enhet { get; set; } = null!;
        [Display(Name = "Enhetspris")]
        public decimal Enhetspris { get; set; }

        public virtual Enhet EnhetNavigation { get; set; } = null!;
    }
}
