using System.Collections.Generic;

namespace SGRMA.Model
{
    public partial class ImenuItem
    {
        public ImenuItem()
        {
            ImenuItemRols = new HashSet<ImenuItemRol>();
        }
        public int ImenuItemStamp { get; set; }
        public string Text { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? RouterLink { get; set; }
        public int? ImenuStamp { get; set; }

        public virtual Imenu? ImenuNavigation { get; set; }
        public virtual ICollection<ImenuItemRol> ImenuItemRols { get; set; }
    }
}
