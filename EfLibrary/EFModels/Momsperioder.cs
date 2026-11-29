using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(MomsperiodStart) , IsUnique = true)]
    public partial class Momsperioder
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Momsperiod start")]
        public DateTime? MomsperiodStart { get; set; }
        [Display(Name = "Momsperiod slut")]
        public DateTime? MomsperiodSlut { get; set; }
        [Display(Name = "Senaste inbetalningsdatum")]
        public DateTime? SenasteInbetDatum { get; set; }
        [Display(Name = "Verifikationsnummer")]
        public int? Verifikationsnr { get; set; }
#nullable enable
        public virtual Verifikation? VerifikationsnrNavigation { get; set; }
#nullable restore
    }
}
