using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    [Index(nameof(Benamning), IsUnique = true)]
    public partial class Skattedeklarationskod
    {
        [Key]
        [StringLength(4, MinimumLength = 4)]
        [Display(Name = "Kod")]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(4)")] public string Kod { get; set; } = null!;

        [Display(Name = "Benämning")]
        [MaxLength(450)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(450)")] public string Benamning { get; set; } = null!;
    }
}
