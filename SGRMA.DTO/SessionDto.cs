using System;

namespace SGRMA.DTO
{
    public class SessionDto
    {
        public string Userchave { get; set; }
        public string NomeCompleto { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Cprm { get; set; }
        public bool Usaadmin { get; set; }
        public string? RolDescricao { get; set; }
        public bool SelectCadastro { get; set; }
        public bool SelectRecrutamento { get; set; }
        public bool SelFrecenseamento { get; set; }
        public bool SelFrecenseador { get; set; }
        public bool SelTecnicoCprm { get; set; }
        public bool Selprogramas { get; set; }
        public bool Pcs { get; set; }
        public bool Selpcs { get; set; }
        public bool Selincorp { get; set; }
        public bool Transf { get; set; }
        public bool Uniselpcs { get; set; }
        public bool Uniselincorp { get; set; }
        public bool Sitadiam { get; set; }
        public bool Seltabelas { get; set; }
        public bool Selrelat { get; set; }
        public bool SelRdiversos { get; set; }
        public bool SelRecrutamento { get; set; }
        public bool SelRdeclaracao { get; set; }
        public bool Seldesmob { get; set; }
        public bool SelDesmobiliza { get; set; }
        public bool Seladmin { get; set; }
        public bool SelUtSistema { get; set; }
        public bool SelConfRelatorio { get; set; }
        public bool SelectControlarUtilizadorSistema { get; set; }
        public bool SelectControlarManceboProvincia { get; set; }
        public bool SelRecenProvincia { get; set; }
        public bool Selpais { get; set; }
        public bool SelIncorpMan { get; set; }
        public bool SelDesmobpMan { get; set; }
        public bool SelControlUser { get; set; }
        public bool SelPriEntrada { get; set; }
        public bool SelectDelegado { get; set; }
        public bool SelMilitar { get; set; }
        public bool SelectDeveloper { get; set; }
        public bool Estaactivo { get; set; }
        public bool SelDirectorA { get; set; }
        public bool SelLocalizacaoCprm { get; set; }
        public bool SelMensagemEnvioSms { get; set; }
        public bool SelAntigoSistema { get; set; }
        public bool SelConvocadosParaPcs { get; set; }
        public bool SelIncorporacao { get; set; }
        public bool SelControlIncorporacao { get; set; }
        public bool SelMarcarCompilidoRefratario { get; set; }
        public bool UserChefeRepart { get; set; }
        public bool SuperUtilizador { get; set; }
        public bool Drm { get; set; }
        public bool SelEnviarSms { get; set; }
        public bool SelCombatente { get; set; }
        public bool SelControlarUtilizadorFirmPcs { get; set; }
        public string Token { get; set; }
        public string ResetPasswordToken { get; set; }
        public string ResetPasswordExpiry { get; set; }
        public ControloUserSistemaDto ControloUser { get; set; }
    }
}
