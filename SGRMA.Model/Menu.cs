using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Menu
    {
        public Menu()
        {
            MenuRols = new HashSet<MenuRol>();
        }

        public int IdMenu { get; set; }
        public string Nome { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }

        public virtual ICollection<MenuRol> MenuRols { get; set; }
    }
}
