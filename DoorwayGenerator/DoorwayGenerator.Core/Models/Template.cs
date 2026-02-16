using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoorwayGenerator.Core.Models
{
    public class Template
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public List<string> Macros { get; set; } = new List<string>();
        public Dictionary<string, string> Settings { get; set; } = new Dictionary<string, string>();
    }
}