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
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Signatur { get; set; } = null!;


        [Display(Name = "Förnamn")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Fornamn { get; set; }
        [Display(Name = "Efternamn")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Efternamn { get; set; }

#nullable enable

        [Display(Name = "Telefonnummer")]

        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Telefonnummer { get; set; }
        [Display(Name = "Mobiltelefon")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Mobiltelefon { get; set; }
        [Display(Name = "Personalfunktion")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Personalfunktion { get; set; }
        [Display(Name = "Introduktion via knappar")]
        public bool IntroViaknappar { get; set; }


        public virtual Personalfunktion? PersonalfunktionNavigation { get; set; }
        public virtual ICollection<MenyvalPerson> MenyvalPeople { get; set; }
#nullable restore

    }
}
