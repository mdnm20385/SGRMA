using System;
using System.Collections.Generic;

#nullable disable

namespace SGRMA.Model
{
    public partial class Usuar
    {
        public Usuar()
        {
            Acessos = new HashSet<Acesso>();
            ControloUserFormularios = new HashSet<ControloUserFormulario>();
            ControloUserSistemas = new HashSet<ControloUserSistema>();
            Controlos = new HashSet<Controlo>();
            Emails = new HashSet<Email>();
            Empmodulos = new HashSet<Empmodulo>();
            Telefones = new HashSet<Telefone>();
            UserFotos = new HashSet<UserFoto>();
        }

        public decimal Codusar { get; set; }
        public string Userchave { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Usaadmin { get; set; }
        public string Sexo { get; set; }
        public string Login { get; set; }
        public string Cprm { get; set; }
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
        public string Patente { get; set; }
        public string NivelAcademico { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public bool SelectDeveloper { get; set; }
        public bool Estaactivo { get; set; }
        public bool? SelDirectorA { get; set; }
        public bool? SelLocalizacaoCprm { get; set; }
        public bool? SelMensagemEnvioSms { get; set; }
        public bool? SelAntigoSistema { get; set; }
        public bool? SelConvocadosParaPcs { get; set; }
        public bool? SelIncorporacao { get; set; }
        public bool? SelControlIncorporacao { get; set; }
        public bool? SelMarcarCompilidoRefratario { get; set; }
        public bool? UserChefeRepart { get; set; }
        public bool? SuperUtilizador { get; set; }
        public bool? Drm { get; set; }
        public string FotoUrl { get; set; }
        public bool? SelEnviarSms { get; set; }
        public bool? SelCombatente { get; set; }
        public bool? SelControlarUtilizadorFirmPcs { get; set; }
        public string? RolStamp { get; set; }
        public string Token { get; set; } 
        public string ResetPasswordToken { get; set; }
        public DateTime ResetPasswordExpiry { get; set; }

        public virtual Rol IdRolNavigation { get; set; }
        public virtual ICollection<Acesso> Acessos { get; set; }
        public virtual ICollection<ControloUserFormulario> ControloUserFormularios { get; set; }
        public virtual ICollection<ControloUserSistema> ControloUserSistemas { get; set; }
        public virtual ICollection<Controlo> Controlos { get; set; }
        public virtual ICollection<Email> Emails { get; set; }
        public virtual ICollection<Empmodulo> Empmodulos { get; set; }
        public virtual ICollection<Telefone> Telefones { get; set; }
        public virtual ICollection<UserFoto> UserFotos { get; set; }
    }
}
