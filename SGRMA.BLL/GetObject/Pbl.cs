using System;
using System.Globalization;

namespace SGRMA.BLL.GetObject
{
    public static class Pbl
    {
        #region Região de Definição de Propriedades Públicas 

        public static string Login { get; set; } = "";

        public static string LoginNome { get; set; } = "";
        public static string Condicao1 { get; set; }
        public static bool UsrAdmin { get; set; }
        #endregion

        public static string CsStamp = "";
        public static string Info = "SGRM Software v. 1.0.1";
        public static string MsgCancela = "Deseja Cancelar a Operação ?";
        public static string MsgApaga = "Deseja Eliminar o Registo ?";

        public static string Stamp()
        {
            var moment = DateTime.Now;
            // Year gets 1999.
            var year = moment.Year;
            // Month gets 1 (January).
            var month = moment.Month;
            // Day gets 13.
            var day = moment.Day;
            // Hour gets 3.
            var hour = moment.Hour;
            // Minute gets 57.
            var minute = moment.Minute;
            // Second gets 32.
            var second = moment.Second;
            // Millisecond gets 11.
            var millisecond = moment.Millisecond;
            var stamp = Convert.ToString(millisecond) + "D" + Convert.ToString(year) + Convert.ToString(month) + "SGRM" + Convert.ToString(day) + Convert.ToString(hour) + Convert.ToString(minute) + Convert.ToString(second);
            return stamp;
        }




        public static decimal CToDecimal(string txt)
        {
            decimal saida = 0;
            if (!string.IsNullOrEmpty(txt))
            {
                //decimal.TryParse(txt, out saida);
                decimal.TryParse(txt, NumberStyles.Any, new CultureInfo("en-US"), out saida);
                //decimal.TryParse(txt, NumberStyles.Any, CultureInfo.InvariantCulture, out saida);

            }
            if (txt == null)
            {
                saida = 0;
            }
            return saida;
        }

        public static bool CToBool(string txt)
        {
            var saida = false;
            if (!string.IsNullOrEmpty(txt))
            {
                bool.TryParse(txt, out saida);
            }
            return saida;
        }
        public static bool IsNumeric(string texto)
        {
            texto = texto.Trim();
            double num;
            bool isNum = double.TryParse(texto, out num);
            return isNum;
        }
        public static DateTime SqlDate { get; set; }
        public static string UsrChave { get; internal set; }
        public static bool Pcs { get; set; }
        public static bool SelectPcs { get; set; }
        public static bool SelectIncorp { get; set; }
        public static bool Transferencia { get; set; }
        public static bool UniSelectPcs { get; set; }
        public static bool UniSelectIncorp { get; set; }
        public static bool SituacaoAdiament { get; set; }
        public static bool SelectProgramas { get; set; }
        public static bool SelectTabelas { get; set; }
        public static bool SelectRelatorio { get; set; }
        public static bool SelectDesmobilizacao { get; set; }
        public static bool SelectAdministrador { get; set; }
        public static bool SelectIncormpocaoMancebo { get; set; }
        public static bool SelectDesmobiMancebo { get; set; }
        public static bool SelectControloUser { get; set; }
        public static bool SelectPrimeiraEntrada { get; set; }
        public static decimal Altura { get; set; }
        public static string SelectUser { get; set; }
        public static bool SelectCadastro { get; set; }
        public static bool SelectRecrutamento { get; set; }
        public static bool SelectDelegado { get; set; }
        public static bool SelectControlarUtilizadorSistema { get; set; }
        public static bool SelectControlarManceboProvincia { get; set; }
        public static string UtilizadorSistemaCprm { get; set; }
        public static bool Delegado { get; set; }
        public static bool SelFRecenseamento { get; set; }
        public static bool SelFRecenseador { get; set; }
        public static bool SelTecnicoCprm { get; set; }
        public static bool SelectRDiversos { get; set; }
        public static bool SelectRDeclaracao { get; set; }
        public static bool SelectDesmobiliza { get; set; }
        public static bool SelectUtSistema { get; set; }
        public static bool SelectConfRelatorio { get; set; }
        public static bool SelectRecenProvincia { get; set; }
        public static bool SelectDeveloper { get; set; }
        public static bool ContaEstaActivo { get; set; }
        public static bool SelDirectorAnacional { get; set; }
        public static bool SelectLocalizacaoCprm { get; set; }
        public static string Senha { get; set; }
        public static bool SelAntigoSistema { get; set; }
        public static bool SelConvocadosParaPCS { get; set; }
        public static bool SelIncorporacao { get; set; }
        public static bool SelControlIncorporacao { get; set; }
        public static bool SelMarcarCompilidoRefratario { get; set; }
        public static string FullComputerName { get; set; }
        public static string InicioForm { get; set; } = "Início";
        public static string FechoForm { get; set; } = "Fecho";
        public static bool Drm { get; set; }
        public static bool SuperUtilizador { get; set; }
        public static bool SelEnviarSms { get; set; }
        public static bool SelCombatente { get; internal set; }

        public static string SqlDateTime()
        {
            var data = DateTime.Now;
            var dia = SqlDate.Day;
            var mes = SqlDate.Month;
            var ano = SqlDate.Year;
            var hora = SqlDate.ToString("HH:mm");

            //return $"{ano}-{mes}-{dia} {hora} ";
            return $"{ano}-{mes}-{dia}";
        }

        public static DateTime SqlMinDateTime()
        {
            var dataString = "01/01/1753";
            var dataResult = Convert.ToDateTime(dataString);
            return dataResult;
        }
        public static string GetNimMask(string num, string codcprm, string ano)
        {
            var xx = string.Empty;
            var leng = num.Length;
            if (codcprm.Length == 1)
            {
                codcprm = "0" + codcprm;
            }
            switch (leng)
            {
                case 1:
                    xx = ano + codcprm + "00000" + num;
                    break;
                case 2:
                    xx = ano + codcprm + "0000" + num;
                    break;
                case 3:
                    xx = ano + codcprm + "000" + num;
                    break;
                case 4:
                    xx = ano + codcprm + "00" + num;
                    break;
                case 5:
                    xx = ano + codcprm + "0" + num;
                    break;
                case 6:
                    xx = ano + codcprm + num;
                    break;

            }

            return xx;
        }
    }
}
