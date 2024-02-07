using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGRMA.DTO
{
    public class PsicotDto
    {
        public string Codpsic { get; set; }
        public string Psicotchave { get; set; }
        public string Sinc { get; set; }
        public string Dit { get; set; }
        public string Prenpsic { get; set; }
        public string Aritm { get; set; }
        public string Calig { get; set; }
        public string? DataReal { get; set; }
        public string Picschave { get; set; }
        public string NomeControlador { get; set; }
        public string ProvRealizacao { get; set; }
        public string DistRealizacao { get; set; }
        public string Cprm { get; set; }

        //Outras prop
        public string ProvPsicotecnicochave { get; set; }
        public string Psicotecnicochave { get; set; }
        public string ProvRealizachave { get; set; }
        public string DistRealizachave { get; set; }
        public int No { get; set; }
    }
}
