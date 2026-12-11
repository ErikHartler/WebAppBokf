using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Produkt
    {
        [Display(Name = "Produkt/tjänst")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string ProduktTjanst { get; set; } = null!;
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Beskrivning { get; set; }
        [Display(Name = "Enhet")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Enhet { get; set; } = null!;
        [Display(Name = "Enhetspris")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]  
        public decimal Enhetspris { get; set; }

        public virtual Enhet EnhetNavigation { get; set; } = null!;
    }
}
