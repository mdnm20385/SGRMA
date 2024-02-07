#nullable disable

namespace SGRMA.Model
{
    public partial class Junta
    {
        public string Juntachave { get; set; }
        public string Nome { get; set; }
        public string Funcao { get; set; }
        public string Picschave { get; set; }

        public virtual Pic PicschaveNavigation { get; set; }
    }
}
