using System.Collections.Generic;

namespace SGRMA.DTO.MenuCore
{
    public class NavDataDto
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public string Icon { get; set; } = null!;
        public IconComponentDto IconComponent { get; set; }
        public BadgeDto Badge { get; set; }
        public bool Title { get; set; }
        public LinkPropsDto LinkProps { get; set; }
        public List<NavDataItemDto> Children { get; set; }
    }
}
