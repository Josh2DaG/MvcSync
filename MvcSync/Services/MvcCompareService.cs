using MvcSync.Attributes;
using MvcSync.Config;
using MvcSync.Enums;
using MvcSync.Models;
using MvcSync.Services.Abstract;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MvcSync.Services
{
    public class MvcCompareService : IMvcCompareService
    {
        private MvcCompareConfig _config;
        private FrontEndModelParsingService _feModelParsingService;

        public MvcCompareService(MvcCompareConfig config = null)
        {
            if (config == null)
            {
                config = new MvcCompareConfig();
            }

            _config = config;
            _config.ValidateConfig();

            _feModelParsingService = new FrontEndModelParsingService(_config);
        }

        public string CheckMvcSyncAndCreateHtml(Assembly assembly)
        {
            IEnumerable<FrontendModel> frontEndModels;
            List<BackendModel> backEndModels = new List<BackendModel>();

            // Get the list of C# models with the MvcModel attribute
            IEnumerable<Type>? cSbackendModels = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes()
                .Where(t => t.IsDefined(typeof(MvcModelAttribute))));

            foreach (Type? cSbackendModel in cSbackendModels)
            {
                MvcModelAttribute mvcAttribute = (MvcModelAttribute)Attribute.GetCustomAttribute(cSbackendModel, typeof(MvcModelAttribute));
                BackendModel beModel = new BackendModel()
                {
                    Name = cSbackendModel.Name,
                    FrontEndName = mvcAttribute.FrontEndModelName
                };

                // Iterate each property on the model and add to comparison
                var props = cSbackendModel.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                foreach (PropertyInfo propertyInfo in props)
                {
                    CompareClassPropertyModel pModel = new CompareClassPropertyModel()
                    {
                        Name = propertyInfo.Name,
                        DataTypeName = propertyInfo.PropertyType.Name,
                    };

                    // Check type against common types. Any which are not included or supported will fall under 'unknown' with a type name given.
                    if (propertyInfo.PropertyType == typeof(string) || propertyInfo.PropertyType == typeof(DateTime) || propertyInfo.PropertyType == typeof(char))
                    {
                        pModel.DataType = DataType.String;
                    }
                    else if (propertyInfo.PropertyType == typeof(bool))
                    {
                        pModel.DataType = DataType.Bool;
                    }
                    else if (propertyInfo.PropertyType == typeof(int) || propertyInfo.PropertyType == typeof(byte) || propertyInfo.PropertyType == typeof(sbyte) ||
                        propertyInfo.PropertyType == typeof(decimal) || propertyInfo.PropertyType == typeof(float) || propertyInfo.PropertyType == typeof(double) ||
                        propertyInfo.PropertyType == typeof(short) || propertyInfo.PropertyType == typeof(ushort) || propertyInfo.PropertyType == typeof(uint))
                    {
                        pModel.DataType = DataType.Integer;
                    }
                    else
                    {
                        pModel.DataType = DataType.Unknown;
                    }

                    beModel.Properties.Add(pModel);
                }

                backEndModels.Add(beModel);
            }

            // Pull front end models from configured static file dirs
            frontEndModels = _feModelParsingService.GetFrontendModelsFromDir();
            
            // Iterate backend models to attempt to match to a frontend model by name
            foreach (BackendModel? beModel in backEndModels)
            {
                // If a match by name is found, set the sync at the model level = true
                FrontendModel? feModel = frontEndModels.Where(m => m.IsSynced == false && m.Name == beModel.FrontEndName).FirstOrDefault();
                if (feModel != null)
                {
                    feModel.IsSynced = true;
                    beModel.IsSynced = true;
                }

                // Iterate backend model props to match to frontend model
                foreach (var prop in beModel.Properties)
                {
                    // Check whether property names and data types match. If the names do not match, the property is unsynced.
                    CompareClassPropertyModel? pModel = feModel?.Properties.Where(p => p.Name == prop.Name).FirstOrDefault();
                    if (pModel != null)
                    {
                        // If data types match, set sync status to synced. If not, set to partial.
                        if (pModel.DataType == prop.DataType)
                        {
                            pModel.SyncStatus = SyncType.Synced;
                        }
                        else
                        {
                            pModel.SyncStatus = SyncType.Partial;
                        }
                    }
                }
            }

            return GenerateHtmlContent(frontEndModels, backEndModels);
        }


        private string GenerateHtmlContent(IEnumerable<FrontendModel> frontendModels, IEnumerable<BackendModel> backendModels)
        {
            string generatedHtml = File.ReadAllText(_config.MvcIndexHtmlPath);

            string currentHtml = "";
            if (backendModels.Count() < 1)
            {
                currentHtml += "<p class='warn'>No backend classes found to compare!</p>";
            }
            else
            {
                currentHtml += "<div>";
                foreach (var model in backendModels.Where(m => m.IsSynced == false))
                {
                    currentHtml += $"<li>{model.Name}</li>";
                }
                currentHtml += "</div>";
            }
            generatedHtml = generatedHtml.Replace("{{BACKEND_MODELS}}", currentHtml);
            currentHtml = "";


            if (frontendModels.Count() < 1)
            {
                currentHtml += "<p class='warn'>No frontend classes found to compare!</p>";
            }
            else
            {
                currentHtml += "<div>";
                foreach (var model in frontendModels.Where(m => m.IsSynced == false))
                {
                    currentHtml += $"<li>{model.Name}</li>";
                }
                currentHtml += "</div>";
            }
            generatedHtml = generatedHtml.Replace("{{FRONTEND_MODELS}}", currentHtml);
            currentHtml = "";


            if (backendModels.Where(m => m.IsSynced).Any())
            {
                currentHtml += "<p class='warn'>No synced models to display.</p>";
            }
            else
            {
                currentHtml += "<div>";
                foreach (var model in backendModels.Where(m => m.IsSynced))
                {
                    currentHtml += $"<li>{model.Name}</li>";
                }
                currentHtml += "</div>";
            }
            generatedHtml = generatedHtml.Replace("{{SYNCED_MODELS}}", currentHtml);
            currentHtml = "";

            return generatedHtml;
                
        }
    }
}
