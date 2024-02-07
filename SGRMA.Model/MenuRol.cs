using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class MenuRol
    {
        public int IdMenuRol { get; set; }
        public int? IdMenu { get; set; }
        public string? RolStamp { get; set; }

        public virtual Menu IdMenuNavigation { get; set; }
        public virtual Rol IdRolNavigation { get; set; }
    }
}
