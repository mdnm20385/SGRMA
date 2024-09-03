using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SGRMA.Model
{
    public partial class Imenu
    {
        public Imenu()
        {
            ImenuItemRols = new HashSet<ImenuItemRol>();
            ImenuItems = new HashSet<ImenuItem>();
            MenuRols = new HashSet<MenuRol>();
        }
        [Key]
        public int ImenuStamp { get; set; }
        public string Text { get; set; } = null!;
        public string Icon { get; set; } = null!;
        public string? RouterLink { get; set; }

        public virtual ICollection<ImenuItemRol> ImenuItemRols { get; set; }
        public virtual ICollection<ImenuItem> ImenuItems { get; set; }
        public virtual ICollection<MenuRol> MenuRols { get; set; }
    }
}
