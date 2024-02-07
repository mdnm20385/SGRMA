#nullable disable

namespace SGRMA.Model
{
    public partial class Localid
    {
        public decimal Codlocalid { get; set; }
        public string Localidchave { get; set; }
        public string Descricao { get; set; }
        public string Padchave { get; set; }
        public decimal Codpad { get; set; }

        public virtual Pad PadchaveNavigation { get; set; }
    }
}
