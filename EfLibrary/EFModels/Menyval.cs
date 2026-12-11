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
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string Kod { get; set; }
        [Display(Name = "Meny")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Meny { get; set; }

#nullable enable
        [Display(Name = "Beskrivning")]
        [MaxLength(100)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(100)")] public string? Beskrivning { get; set; }
        [Display(Name = "Formulär")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Form { get; set; }
        [Display(Name = "Rapport")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Report { get; set; }
        [Display(Name = "Fråga")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? Query { get; set; }
        [Display(Name = "Shell-funktion")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string? ShellFunction { get; set; }

        public virtual Meny? MenyNavigation { get; set; }
#nullable restore
        public virtual ICollection<MenyvalPerson> MenyvalPeople { get; set; }
        public virtual ICollection<MenyvalPersFunkt> MenyvalPersFunkts { get; set; }
    }
}
