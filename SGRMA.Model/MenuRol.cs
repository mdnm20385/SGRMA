#nullable disable

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGRMA.Model
{
    public partial class MenuRol
    {
        [Key]
        public int IdMenuRol { get; set; }
        [ForeignKey(nameof(ImenuStamp))]
        public int ImenuStamp { get; set; }
        public virtual Imenu ImenuStampNavigation { get; set; }
        [ForeignKey(nameof(RolStamp))]
        public string RolStamp { get; set; }
        public virtual Rol RolStampNavigation { get; set; }
        
    }
}
