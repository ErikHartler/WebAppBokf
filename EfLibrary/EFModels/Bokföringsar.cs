using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    [Index(nameof(Bokforingsar), IsUnique = true)]
    public partial class Bokföringsar
    {
        [Display(Name = "Bokföringsår")]
        [MaxLength(4)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(4)")] public string Bokforingsar { get; set; } = null!;

        [Display(Name = "Start")]
        public DateTime? Start { get; set; }
        [Display(Name = "Slut")]
        public DateTime? Slut { get; set; }
        [Display(Name = "Stängt?")]
        public bool OmStangt { get; set; }
    }
}
