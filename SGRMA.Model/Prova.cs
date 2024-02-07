using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Prova
    {
        public string ProvaChave { get; set; }
        public string Caminho { get; set; }
        public byte[] Documento { get; set; }
        public string Picschave { get; set; }

        public virtual Pic PicschaveNavigation { get; set; }
    }
}
