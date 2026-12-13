using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace MvcSync.Config
{
    public class MvcCompareConfig
    {
        /// <summary>
        /// The absolute path to SPA files under '/src'
        /// </summary>
        public string BaseSrcPath { get; set; }

        /// <summary>
        /// The relative directory paths under /src/.. which contain model files. Does NOT search subfolders.
        /// </summary>
        public List<string> FrontendModelRelativeDir { get; set; } = new List<string>();

        public readonly string MvcIndexHtmlPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Resources\\mvcCompareIndex.html");


        public void ValidateConfig()
        {
            // Check that the BaseSrcPath has a value and ends in '/src'
            if (string.IsNullOrEmpty(BaseSrcPath) || !BaseSrcPath.ToLower().EndsWith("src"))
            {
                throw new ArgumentException($"'{nameof(BaseSrcPath)} should not be null and should point to the SPA '/src' directory.");
            }

            // Ensure that the path '/src' exists
            if (!Directory.Exists(BaseSrcPath))
            {
                throw new ArgumentException($"Directory not found: '{nameof(BaseSrcPath)}'");
            }

            if (FrontendModelRelativeDir == null || FrontendModelRelativeDir.Count < 1)
            {
                throw new ArgumentException($"'{nameof(FrontendModelRelativeDir)} must contain at least one directory to search for frontend models.");
            }
        }
    }
}
