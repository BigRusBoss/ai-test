using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DoorwayGenerator.Core.Models;

namespace DoorwayGenerator.Core.Services
{
    public class DoorwayGenerator
    {
        private readonly TemplateProcessor _templateProcessor;

        public DoorwayGenerator()
        {
            _templateProcessor = new TemplateProcessor();
        }

        public void GenerateDoorwayPages(List<DoorwayPage> pages, Template template, string outputDirectory)
        {
            foreach (var page in pages)
            {
                // Prepare replacements dictionary with page data
                var replacements = new Dictionary<string, string>
                {
                    {"{TITLE}", page.Title},
                    {"{CONTENT}", page.Content},
                    {"{URL}", page.Url},
                    {"{KEYWORDS}", string.Join(", ", page.Keywords)},
                    {"{CATEGORY}", page.Category},
                    {"{LOCATION}", page.Location}
                };

                // Add meta tags replacements
                foreach (var metaTag in page.MetaTags)
                {
                    replacements[$"{{{metaTag.Key.ToUpper()}}}"] = metaTag.Value;
                }

                // Process the template with replacements
                var processedContent = _templateProcessor.ProcessTemplate(template, replacements);

                // Create output file path
                var outputFile = Path.Combine(outputDirectory, $"{page.Url}.html");

                // Save the processed template
                _templateProcessor.SaveProcessedTemplate(processedContent, outputFile);
            }
        }
    }
}