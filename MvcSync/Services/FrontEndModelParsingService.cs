using MvcSync.Enums;
using MvcSync.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace MvcSync.Services
{
    internal class FrontEndModelParsingService
    {
        private Config.MvcCompareConfig _config;
        private Regex _classNameRegex = new Regex(@"export\s*[\r\n]*(interface|class)\s*[\r\n]*([a-zA-Z]+)");
        private Regex _classPropertyRegex = new Regex(@"\s*(\w+):\s*([a-zA-Z]+);");
        private Regex _classParentRegex = new Regex(@"[extends|implements]\s+([a-zA-Z]+)");

        public FrontEndModelParsingService(Config.MvcCompareConfig config) 
        {
            _config = config;
        }

        public IEnumerable<FrontendModel> GetFrontendModelsFromDir()
        {
            List<FrontendModel> results = new List<FrontendModel>();
            foreach (string dir in _config.FrontendModelRelativeDir)
            {
                string fullDir = Path.Combine(_config.BaseSrcPath, dir);
                if (!Directory.Exists(fullDir))
                {
                    throw new ArgumentException($"Frontend directory '{fullDir}' not found.");
                }

                foreach (string file in Directory.GetFiles(fullDir, "*.ts*"))
                {
                    IEnumerable<FrontendModel> models = GetFrontEndModelsFromFile(file);
                    results.AddRange(models);
                }
            }

            return results;
        }

        private IEnumerable<FrontendModel> GetFrontEndModelsFromFile(string filePath)
        {
            List<FrontendModel> results = new List<FrontendModel>();
            FrontendModel currentModel = null;
            bool inClass = false;

            string[] fileContents = File.ReadAllLines(filePath);

            foreach (string line in fileContents) 
            {
                Match classNameMatch = _classNameRegex.Match(line);
                if (classNameMatch.Success)
                {
                    currentModel = new FrontendModel()
                    {
                        Name = classNameMatch.Groups[2].Value,
                        FileName = Path.GetFileName(filePath),
                    };

                    /* TODO
                    // Check whether this class is inherited
                    Match implmentationMatch = _classParentRegex.Match(line);
                    if (implmentationMatch.Success)
                    {
                        currentModel.ParentModel = implmentationMatch.Groups[2].Value;
                    }
                    */

                        inClass = true;
                }

                if (line.Contains("}"))
                {
                    if (currentModel != null)
                    {
                        results.Add(currentModel);
                        currentModel = null;
                        inClass = false;
                    }
                }

                if (inClass)
                {
                    Match classPropertyMatch = _classPropertyRegex.Match(line);

                    if (classPropertyMatch.Success)
                    {
                        // First letter of class property name should be uppercase to match backend model property names
                        string name = classPropertyMatch.Groups[1].Value;
                        name = Char.ToUpperInvariant(name[0]) + name.Substring(1);
                        CompareClassPropertyModel prop = new CompareClassPropertyModel()
                        {
                            Name = name,
                            DataTypeName = classPropertyMatch.Groups[2].Value,
                        };

                        switch (prop.DataTypeName)
                        {
                            case "string":
                                prop.DataType = DataType.String;
                                break;
                            case "number":
                                prop.DataType = DataType.Integer;
                                break;
                            case "boolean":
                                prop.DataType = DataType.Bool;
                                break;
                            default:
                                prop.DataType = DataType.Unknown;
                                break;
                        }

                        currentModel.Properties.Add(prop);
                    }
                }
            }

            return results;
        }
    }
}
