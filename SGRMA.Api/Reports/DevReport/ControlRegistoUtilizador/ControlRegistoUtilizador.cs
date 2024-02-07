using System;

namespace SGRMA.Api.Reports.DevReport.ControlRegistoUtilizador
{
    public class ControlRegistoUtilizador
    {
        public decimal Codusar { get; set; }
        public string Userchave { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Login { get; set; }
        public bool Usaadmin { get; set; }
        public bool Pcs { get; set; }
        public bool Selpcs { get; set; }
        public bool Transf { get; set; }
        public bool Uniselpcs { get; set; }
        public bool Selincorp { get; set; }
        public bool Uniselincorp { get; set; }
        public bool Sitadiam { get; set; }
        public bool Selpais { get; set; }
        public string Cprm { get; set; }
        public bool Selprogramas { get; set; }
        public bool Seltabelas { get; set; }
        public bool Selrelat { get; set; }
        public bool Seldesmob { get; set; }
        public bool Seladmin { get; set; }
        public bool SelIncorpMan { get; set; }
        public bool SelDesmobpMan { get; set; }
        public bool SelControlUser { get; set; }
        public bool SelPriEntrada { get; set; }

    }
}
