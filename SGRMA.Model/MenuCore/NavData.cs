using System.Collections.Generic;

namespace SGRMA.Model.MenuCore
{
    public class NavData
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public IconComponent IconComponent { get; set; }
        public Badge Badge { get; set; }
        public bool Title { get; set; }
        public LinkProps LinkProps { get; set; }
        public List<NavData> Children { get; set; }
    }
}
