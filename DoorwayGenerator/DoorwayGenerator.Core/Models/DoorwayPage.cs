using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoorwayGenerator.Core.Models
{
    public class DoorwayPage
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }
        public Dictionary<string, string> MetaTags { get; set; } = new Dictionary<string, string>();
        public List<string> Keywords { get; set; } = new List<string>();
        public string Category { get; set; }
        public string Location { get; set; }
    }
}