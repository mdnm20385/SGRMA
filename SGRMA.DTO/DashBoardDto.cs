using System.Collections.Generic;

namespace SGRMA.DTO
{
    public class DashBoardDto
    {
        public int? TotalFirm { get; set; }
        public int? TotalProntoIncorp { get; set; }
        public int? TotalAc { get; set; }
        public int? TotalInapto { get; set; }
        public int? TotalGeralFirm { get; set; }
        public int? TotalGeralProntoIncorp { get; set; }
        public int? TotalGeralAc { get; set; }
        public int? TotalGeralInapto { get; set; }
        public string DiaSemana { get; set; }
        public string DataSemana { get; set; }
        public int Contador { get; set; }
        public string NomeProv { get; set; }
        public int TotalRi { get; set; }
        public int TotalDesm { get; set; }
        public string AnoDesm { get; set; }
        public int Codprov { get; set; }
        public string FirmPcs { get; set; }
    }
}
