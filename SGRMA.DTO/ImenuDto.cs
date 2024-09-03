using System.Collections.Generic;

namespace SGRMA.DTO
{
    public class ImenuDto
    {
        public int ImenuStamp { get; set; }
        public string Text { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? RouterLink { get; set; }
        public string RolStamp { get; set; }
        public List<ImenuItemDto> ImenuItems { get; set; }
    }
}
