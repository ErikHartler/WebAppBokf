using System.Collections.Generic;
using System.Linq;
using EFData;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace WebAppCRUD
{
    public class ViewDataHelper(BokforingContext context)
    {
        BokforingContext _context = context;
        public  IEnumerable<SelectListItem> PopulateFakturanr(int? fakturanummer)
        {
            var returnvalue=new List<SelectListItem>() { new() { Text = "-- Välj --", Value = string.Empty } };
            returnvalue.AddRange(_context.Faktura
                .OrderByDescending(f => f.Fakturanummer)
                .ToList()
                .Select(f => new SelectListItem {
                    Value = f.Fakturanummer.ToString(),
                    Text = $"{f.Fakturanummer} - {f.Kundnamn} - {f.BeloppInklMomsKr?.ToString("C") ?? string.Empty}",
                    Selected = f.Fakturanummer == fakturanummer
                })
                .ToList());
            return returnvalue; 
        }

        public IEnumerable<SelectListItem> PopulateKundnr(int? kundnummer)
        {
            var returnvalue=new List<SelectListItem>() { new() { Text = "-- Välj --", Value = string.Empty } };
            returnvalue.AddRange(_context.Kund
                .OrderBy(k => k.Kundnamn)
                .ToList()
                .Select(k => new SelectListItem {
                    Value = k.Kundnummer.ToString(),
                    Text = $"{k.Kundnummer} - {k.Kundnamn}",
                    Selected = k.Kundnummer == kundnummer
                })
                .ToList());
            return returnvalue;
        }
    }
}
