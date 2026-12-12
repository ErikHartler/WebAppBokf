using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    [Index(nameof(Bokforingsar), IsUnique = true)]
    public partial class Bokföringsar
    {
        [Display(Name = "Bokföringsår")]
        [MaxLength(4)]
        [Column(TypeName = "varchar(4)")] public string Bokforingsar { get; set; } = null!;

        [Display(Name = "Start")]

        
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Start { get; set; }
        [Display(Name = "Slut")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Slut { get; set; }
        [Display(Name = "Stängt?")]
        public bool OmStangt { get; set; }
    }
}
