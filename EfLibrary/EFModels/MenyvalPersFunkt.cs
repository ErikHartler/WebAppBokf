using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Personalfunktion), nameof(Menyvalsnummer), IsUnique = true)]
    public partial class MenyvalPersFunkt
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Personalfunktion")]
        public string Personalfunktion { get; set; } = null!;
        [Display(Name = "Menyvalsnummer")]
        public int Menyvalsnummer { get; set; }


        public virtual Menyval MenyvalsnummerNavigation { get; set; }
        public virtual Personalfunktion PersonalfunktionNavigation { get; set; } = null!;
    }
}
