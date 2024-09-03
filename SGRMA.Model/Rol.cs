using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Rol
    {
        public Rol()
        {
            ImenuItemRols = new HashSet<ImenuItemRol>();
            MenuRols = new HashSet<MenuRol>();
            Usuars = new HashSet<Usuar>();
        }

        public string RolStamp { get; set; }
        public int Codigo { get; set; }
        public string Nome { get; set; }
        public DateTime? DataRegisto { get; set; }

        public virtual ICollection<ImenuItemRol> ImenuItemRols { get; set; }
        public virtual ICollection<MenuRol> MenuRols { get; set; }
        public virtual ICollection<Usuar> Usuars { get; set; }
    }
}
