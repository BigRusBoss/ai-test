using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DoorwayGenerator.Core.Models;

namespace DoorwayGenerator.Core.Services
{
    public class TemplateProcessor
    {
        public Template LoadWordPressTemplate(string templatePath)
        {
            var template = new Template
            {
                Name = Path.GetFileNameWithoutExtension(templatePath),
                Path = templatePath
            };

            // Read the template file
            var content = File.ReadAllText(templatePath);
            
            // Find all macros in the template
            var macroRegex = new Regex(@"\{(\w+)\}", RegexOptions.IgnoreCase);
            var matches = macroRegex.Matches(content);
            
            foreach (Match match in matches)
            {
                var macro = match.Value;
                if (!template.Macros.Contains(macro))
                {
                    template.Macros.Add(macro);
                }
            }

            return template;
        }

        public string ProcessTemplate(Template template, Dictionary<string, string> replacements)
        {
            var content = File.ReadAllText(template.Path);
            
            foreach (var replacement in replacements)
            {
                content = content.Replace(replacement.Key, replacement.Value);
            }
            
            return content;
        }

        public void SaveProcessedTemplate(string content, string outputPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            File.WriteAllText(outputPath, content);
        }
    }
}