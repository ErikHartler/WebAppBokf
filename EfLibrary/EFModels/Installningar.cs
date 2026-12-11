using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfLibrary.EFModels
{
    public partial class Installningar
    {
        [Display(Name = "Id")]
        public int Id { get; set; }


        [Display(Name = "Bokföringår fr o m")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]  
        public DateTime? BokforingsarFrom { get; set; }
        [Display(Name = "Bokföringår t o m")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? BokforingsarTom { get; set; }
        [Display(Name = "Bolagsnamn")]
        [Required]
        [StringLength(100)]
        [Column(TypeName = "varchar(100)")]
        public string Bolagsnamn { get; set; }
        [Display(Name = "Organisationsnummer")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string Organisationsnr { get; set; }
        [Display(Name = "Ingående moms-konto")]
#nullable enable
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoIngMoms { get; set; }
        [Display(Name = "Utgående moms-konto")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoUtgMoms { get; set; }
        [Display(Name = "Momsavstämning-konto")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoMomsAvstamning { get; set; }
        [Display(Name = "Intakter-konto fr o m")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoIntakterFrom { get; set; }
        [Display(Name = "Intakter-konto t o m")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoIntakterTom { get; set; }
        [Display(Name = "Intakter-konto kund")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string?   KontoIntakterKund { get; set; }
        [Display(Name = "Fordran-konto fr o m")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoFordranFrom { get; set; }
        [Display(Name = "Fordran-konto t o m")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoFordranTom { get; set; }
        [Display(Name = "Fordran-konto kund")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoFordranKund { get; set; }

        public virtual Konto? KontoFordranFromNavigation { get; set; }
        public virtual Konto? KontoFordranKundNavigation { get; set; }
        public virtual Konto? KontoFordranTomNavigation { get; set; }
        public virtual Konto? KontoIngMomsNavigation { get; set; }
        public virtual Konto? KontoIntakterFromNavigation { get; set; }
        public virtual Konto? KontoIntakterKundNavigation { get; set; }
        public virtual Konto? KontoIntakterTomNavigation { get; set; }
        public virtual Konto? KontoMomsAvstamningNavigation { get; set; }
        public virtual Konto? KontoUtgMomsNavigation { get; set; }
#nullable restore

    }
}
