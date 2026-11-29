using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Signatur), IsUnique = true)]
    public partial class Personal
    {
        public Personal()
        {
            MenyvalPeople = new HashSet<MenyvalPerson>();
        }

        [Display(Name = "Signatur")]
        public string Signatur { get; set; } = null!;


        [Display(Name = "Förnamn")]
        public string Fornamn { get; set; }
        [Display(Name = "Efternamn")]
        public string Efternamn { get; set; }

#nullable enable

        [Display(Name = "Telefonnummer")]

        public string? Telefonnummer { get; set; }
        [Display(Name = "Mobiltelefon")]
        public string? Mobiltelefon { get; set; }
        [Display(Name = "Personalfunktion")]
        public string? Personalfunktion { get; set; }
        [Display(Name = "Introduktion via knappar")]
        public bool IntroViaknappar { get; set; }


        public virtual Personalfunktion? PersonalfunktionNavigation { get; set; }
        public virtual ICollection<MenyvalPerson> MenyvalPeople { get; set; }
#nullable restore

    }
}
