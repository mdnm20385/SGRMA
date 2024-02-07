using System.Collections.Generic;

namespace SGRMA.Model
{
    public partial class Imenu
    {
        public Imenu()
        {
            ImenuItems = new HashSet<ImenuItem>();
        }

        public int ImenuStamp { get; set; }
        public string Text { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? RouterLink { get; set; }

        public virtual ICollection<ImenuItem> ImenuItems { get; set; }
    }
}
