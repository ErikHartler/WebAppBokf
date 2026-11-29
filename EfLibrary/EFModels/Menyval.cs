using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Kod), nameof(Menyvalsnr), IsUnique = true)]
    public partial class Menyval
    {
        public Menyval()
        {
            MenyvalPeople = new HashSet<MenyvalPerson>();
            MenyvalPersFunkts = new HashSet<MenyvalPersFunkt>();
        }

        [Display(Name = "Menyvalsnr")]
        public int Menyvalsnr { get; set; }
        [Display(Name = "Menyval")]
        public string Kod { get; set; }
        [Display(Name = "Meny")]
        public string Meny { get; set; }

#nullable enable
        [Display(Name = "Beskrivning")]
        public string? Beskrivning { get; set; }
        [Display(Name = "Formulär")]
        public string? Form { get; set; }
        [Display(Name = "Rapport")]
        public string? Report { get; set; }
        [Display(Name = "Fråga")]
        public string? Query { get; set; }
        [Display(Name = "Shell-funktion")]
        public string? ShellFunction { get; set; }

        public virtual Meny? MenyNavigation { get; set; }
#nullable restore
        public virtual ICollection<MenyvalPerson> MenyvalPeople { get; set; }
        public virtual ICollection<MenyvalPersFunkt> MenyvalPersFunkts { get; set; }
    }
}
