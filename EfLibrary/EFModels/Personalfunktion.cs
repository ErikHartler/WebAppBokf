using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Beskrivning), IsUnique = true)]
    public partial class Personalfunktion
    {
        public Personalfunktion()
        {
            MenyvalPersFunkts = new HashSet<MenyvalPersFunkt>();
            Personals = new HashSet<Personal>();
        }

        [Display(Name = "Funktion")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string Funktion { get; set; } = null!;
        [Display(Name = "Beskrivning")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Beskrivning { get; set; }

        public virtual ICollection<MenyvalPersFunkt> MenyvalPersFunkts { get; set; }
        public virtual ICollection<Personal> Personals { get; set; }
    }
}
