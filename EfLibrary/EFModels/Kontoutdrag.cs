using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfLibrary.EFModels
{
    public partial class Kontoutdrag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "Kundnummer")]
        public int? Kundnummer { get; set; }
       
        [Display(Name = "Frånkontonummer")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Frankontonummer { get; set; }
#nullable enable
        [Display(Name = "Landskod")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string? Landskod { get; set; }
#nullable restore
        [Display(Name = "Bokföringsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public DateTime Bokforingsdatum { get; set; }
        [Display(Name = "Transaktionsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Transaktionsdatum { get; set; }

        [Display(Name = "Valuteringsdatum")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public DateTime Valuteringsdatum { get; set; }
#nullable enable
        [Display(Name = "Referens")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Referens { get; set; }
#nullable restore
        [Display(Name = "Valuta")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Valuta { get; set; }
#nullable enable
        [Display(Name = "Valuta")]
        [MaxLength(4)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(4)")] public string? ValutaKod { get; set; }
#nullable restore
        [Display(Name = "Belopp")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Belopp { get; set; }
        [Display(Name = "Tecken belopp")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string TeckenBelopp { get; set; }
        [Display(Name = "Ursprunglig valuta")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string UrsprungligValuta { get; set; }
        [Display(Name = "Ursprungligt belopp")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal UrsprungligtBelopp { get; set; }
        [Display(Name = "Mottagande kontonummer")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string MottagandeKontonummer { get; set; }
        [Display(Name = "Egen referens ID")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string EgenReferensId { get; set; }
        [Display(Name = "Egen referens")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string EgenReferens { get; set; }
        [Display(Name = "Transaktionskod")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Transaktionskod { get; set; }
        [Display(Name = "Transaktionskodtext")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Transaktionskodtext { get; set; }
        [Display(Name = "Transaktionstext")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Transaktionstext { get; set; }
        [Display(Name = "Händelsetext")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Handelsetext { get; set; }
        [Display(Name = "Saldo")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Saldo { get; set; }
        [Display(Name = "Tecken saldo")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string TeckenSaldo { get; set; }
        [Display(Name = "Bankgironummer")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Bankgironummer { get; set; }

#nullable enable
        [ForeignKey(nameof(Kundnummer))]
        public virtual Kund? KundnummerNavigation { get; set; }

        [ForeignKey(nameof(Frankontonummer))]
        public virtual Konto? FrankontonummerNavigation { get; set; }

        [ForeignKey(nameof(Landskod))]
        public virtual Landskod? LandskodNavigation { get; set; }

        [ForeignKey(nameof(ValutaKod))]
        public virtual Valuta? ValutaNavigation { get; set; }
#nullable restore
    }
}
