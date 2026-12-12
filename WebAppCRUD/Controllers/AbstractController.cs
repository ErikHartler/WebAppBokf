
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using EFData;
using EfLibrary.EFModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WebAppCRUD.Controllers
{
    public abstract class AbstractController  
        :  Controller
    {
        protected readonly BokforingContext _context;
        protected readonly ILogger<AbstractController> _logger;
        protected readonly ViewDataHelper _viewDataHelper;
        protected AbstractController(BokforingContext context)  
        {
            _context = context;
            _viewDataHelper = new ViewDataHelper(_context);
        }
        protected AbstractController(ILogger<AbstractController> logger)
        {
            _logger = logger;
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
            
            if (_context == null || context.Result is not ViewResult viewResult)
            {
                return;
            }

            if (!context.ActionDescriptor.RouteValues.TryGetValue("action", out string actionName) ||
                !new[] { "Create", "Edit", "Details" }.Contains(actionName, StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            object model = viewResult.Model;
            var entityType = model == null ? null : _context.Model.FindEntityType(model.GetType());
            if (entityType == null)
            {
                var modelType = context.Controller.GetType()
                    .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(method => method.Name == actionName)
                    .SelectMany(method => method.GetParameters())
                    .Select(parameter => parameter.ParameterType)
                    .FirstOrDefault(type => _context.Model.FindEntityType(type) != null);
                entityType = modelType == null ? null : _context.Model.FindEntityType(modelType);
            }

            if (entityType == null)
            {
                return;
            }

            bool isDetails = context.ActionDescriptor.RouteValues.TryGetValue("action", out actionName) &&  
                string.Equals(actionName, "Details", StringComparison.OrdinalIgnoreCase);
            var foreignKeyOptions = new Dictionary<string, List<SelectListItem>>();

            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                if (foreignKey.Properties.Count != 1 || foreignKey.PrincipalKey.Properties.Count != 1)
                {
                    continue;
                }
                //if (foreignKey.PrincipalEntityType.ContainingEntityType== Faktura) continue;
                var foreignKeyProperty = foreignKey.Properties[0];
                object selectedValue = model == null ? null : foreignKeyProperty.PropertyInfo?.GetValue(model);
                string selectedText = Convert.ToString(selectedValue, CultureInfo.InvariantCulture);
                var options = new List<SelectListItem> {
                    //if (isDetails)
                    //{
                    //    options.Add(new SelectListItem
                    //    {
                    //        Text = selectedText ?? "(ingen)",
                    //        Value = selectedText ?? string.Empty,
                    //        Selected = true
                    //    });
                    //}
                    //else
                    //{
                    new() { Text = "-- Välj --", Value = string.Empty }
                };

                    var setMethod = typeof(DbContext)
                        .GetMethod(nameof(DbContext.Set), Type.EmptyTypes)?
                        .MakeGenericMethod(foreignKey.PrincipalEntityType.ClrType);
                    if (setMethod?.Invoke(_context, null) is not IEnumerable lookupEntities)
                    {
                        throw new InvalidOperationException(
                            $"Kunde inte ladda uppslagsvärden för främmande nyckel '{foreignKeyProperty.Name}'.");
                    }

                    var principalKey = foreignKey.PrincipalKey.Properties[0];
                    var displayProperty = foreignKey.PrincipalEntityType.GetProperties()
                        .FirstOrDefault(property =>
                            property.ClrType == typeof(string) &&
                            property.Name != principalKey.Name &&
                            new[] { "Beskrivning", "Benamning", "Kundnamn", "Bolagsnamn", "Land", "Namn" }
                                .Contains(property.Name));

                    foreach (object lookupEntity in lookupEntities)
                    {
                        object keyValue = principalKey.PropertyInfo?.GetValue(lookupEntity);
                        string value = Convert.ToString(keyValue, CultureInfo.InvariantCulture);
                        if (value == null)
                        {
                            continue;
                        }

                        string description = displayProperty?.PropertyInfo?.GetValue(lookupEntity) as string;
                        options.Add(new SelectListItem
                        {
                            Value = value,
                            Text = string.IsNullOrWhiteSpace(description) ? value : $"{value} - {description}",
                            Selected = string.Equals(value, selectedText, StringComparison.Ordinal)
                        });
                    }

                    options[0].Selected = selectedValue == null;
                //}

                viewResult.ViewData[foreignKeyProperty.Name] = options;
                foreignKeyOptions[foreignKeyProperty.Name] = options;
            }

            viewResult.ViewData["ForeignKeyOptions"] = foreignKeyOptions;
        }
    }
}
