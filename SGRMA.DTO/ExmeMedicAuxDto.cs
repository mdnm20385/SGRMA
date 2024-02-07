using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGRMA.DTO
{
    public class ExmeMedicAuxDto
    {
        public string ExmeMedicAuxchave { get; set; }
        public string Obesidade { get; set; }
        public string Desnutricao { get; set; }
        public string AcuidOdsemOcu { get; set; }
        public string AcuidOdcomOcu { get; set; }
        public string AcuidOesemOcu { get; set; }
        public string AcuidOecomOcu { get; set; }
        public string AcuidAmbSemOcu { get; set; }
        public string AcuidAmbComOcu { get; set; }
        public string SensCromet { get; set; }
        public string Fonacao { get; set; }
        public string AcuiAudt { get; set; }
        public string ExamDent { get; set; }
        public string PulsoRepouso { get; set; }
        public string PulsoAposEsfor { get; set; }
        public string Pulso1AposEsforc { get; set; }
        public string PressRepoMax { get; set; }
        public string PressRepoMin { get; set; }
        public string PressApoEfMax { get; set; }
        public string PressApoEfMin { get; set; }
        public string LesoesActuais { get; set; }
        public string CotasMedicasS { get; set; }
        public string CotasMedicasI { get; set; }
        public string CotasMedicasV { get; set; }
        public string CotasMedicasA { get; set; }
        public string CotasMedicasG { get; set; }
        public string CotasMedicasE { get; set; }
        public string ConsultHospital { get; set; }
        public string PropostResulMed { get; set; }
        public string PropostAutiliz { get; set; }
        public string PormenorizExame { get; set; }
        public string NomeMedico { get; set; }
        public string Picschave { get; set; }
        public string Cprm { get; set; }

        /// <summary>
        /// Outros dados
        /// </summary>
        public string ProvExmeMedicAuxchave { get; set; }

        public string Medicochave { get; set; }
        public string Peso { get; set; }
        public string Altura { get; set; }
    }
}
