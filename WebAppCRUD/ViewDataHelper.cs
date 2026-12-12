using System.Collections.Generic;
using System.Linq;
using EFData;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace WebAppCRUD
{
    public class ViewDataHelper(BokforingContext context)
    {
        private readonly BokforingContext _context = context;
        public  IEnumerable<SelectListItem> PopulateFakturanr(int? fakturanummer)
        {
            var returnvalue=new List<SelectListItem>() { new() { Text = "-- Välj --", Value = string.Empty } };
            returnvalue.AddRange([.. _context.Faktura
                .AsNoTracking()
                .OrderByDescending(f => f.Fakturanummer)
                .ToList()
                .Select(f => new SelectListItem {
                    Value = f.Fakturanummer.ToString(),
                    Text = $"{f.Fakturanummer} - {f.Kundnamn} - {f.BeloppInklMomsKr?.ToString("C") ?? string.Empty}",
                    Selected = f.Fakturanummer == fakturanummer
                })]);
            return returnvalue; 
        }

        public IEnumerable<SelectListItem> PopulateKundnr(int? kundnummer)
        {
            var returnvalue=new List<SelectListItem>() { new() { Text = "-- Välj --", Value = string.Empty } };
            returnvalue.AddRange([.. _context.Kund 
                .AsNoTracking()
                .OrderBy(k => k.Kundnamn)
                .ToList()
                .Select(k => new SelectListItem {
                    Value = k.Kundnummer.ToString(),
                    Text = $"{k.Kundnummer} - {k.Kundnamn}",
                    Selected = k.Kundnummer == kundnummer
                })]);
            return returnvalue;
        }

        public IEnumerable<SelectListItem> PopulateKontonr()
        {
            var returnvalue = new List<SelectListItem>() { new() { Text = "-- Välj --", Value = string.Empty } };
            returnvalue.AddRange([.. _context.Konto
                .AsNoTracking()
                .OrderBy(k => k.Kontonummer)
                .ToList()
                .Select(k => new SelectListItem {
                    Value = k.Kontonummer.ToString(),
                    Text = $"{k.Kontonummer} - {k.Benamning}"
                })]);
            return returnvalue;
        }
    }
}
