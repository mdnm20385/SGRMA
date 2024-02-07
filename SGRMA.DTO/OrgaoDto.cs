using System;

namespace SGRMA.DTO
{
    public class OrgaoDto
    {
        public decimal CodOrgao { get; set; }
        public string OrgaoStamp { get; set; }
        public string OrgaoDescricao { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
    }
}
