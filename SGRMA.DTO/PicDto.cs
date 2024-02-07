using System;
using System.Collections.Generic;

namespace SGRMA.DTO
{
    public class PicDto
    {
        public string Codpics { get; set; }
        public string Picschave { get; set; }
        public string Cprm { get; set; }
        public string Qcriou { get; set; }
        public DateTime Qcdatahora { get; set; }
        public string Qalterou { get; set; }
        public DateTime Qadatahora { get; set; }
        public string Mancchave { get; set; }
        public long Nim { get; set; }
        public string Nome { get; set; }
        public bool Centro { get; set; }
        public string TipoConvocacao { get; set; }
        public DateTime Datapres { get; set; }
        public bool PassouPcs { get; set; }
        public string Prprov { get; set; }
        public decimal Codprprov { get; set; }
        public string Prdist { get; set; }
        public decimal Codprdist { get; set; }
        public string Prpadm { get; set; }
        public decimal Codprpadm { get; set; }
        public string Prlocalid { get; set; }
        public decimal Codprlocalid { get; set; }
        public string Especialdad { get; set; }
        public ManceboDto Mancebo { get; set; }
        public List<PsicotDto>? Psicot { get; set; }
        public List<ExmeMedicAuxDto>? ExmeMedicAux { get; set; }
        public List<OrientDto>? Orient { get; set; }
        public List<JuntaDto>? Junta { get; set; }
        public List<ManclinguaDto>? Manclingua { get; set; }
        public List<ConheTecnicoDto>? ConheTecnico { get; set; }
        public List<ConheDesportivoDto>? ConheDesportivo { get; set; }

        //
        
        public string Mprov { get; set; }
        public string Mprovchave { get; set; }
        public string Mdist { get; set; }
        public string Mdistchave { get; set; }
        public string Mpadm { get; set; }
        public string Mpadchave { get; set; }
        public string Morquart { get; set; }
        public string Morncasa { get; set; }
        public string Email { get; set; }
        public decimal? Nuit { get; set; }
        public string Sexo { get; set; }
        public string Nacional { get; set; }
        public string Estcivil { get; set; }
        public string Altura { get; set; }
        public decimal Peso { get; set; }
        public decimal? Telef2 { get; set; }
        public decimal? Telef { get; set; }
        public string Morada { get; set; }
        public decimal Filhos { get; set; }
        public string Calcado { get; set; }
        public string Situacao { get; set; }

        //especialid: this.especialidade.triggerValue,
        //especialidchave: this.formularioPcsMancebo.value.especialidchave,

        //nacional: this.formularioPcsMancebo.value.nacional,
        //nuit: this.formularioPcsMancebo.value.nuit,
        //sexo: this.genero.triggerValue,
        //estcivil: this.estadoCivil.triggerValue,
        //datanasc: moment(this.formularioPcsMancebo.value.datanasc).format('YYYY-MM-DD'),
        //altura: this.formularioPcsMancebo.value.altura,
        //calcado: this.formularioPcsMancebo.value.calcado,
        //filhos: this.formularioPcsMancebo.value.filhos,
        //telef: this.formularioPcsMancebo.value.telef,
        //telef2: this.formularioPcsMancebo.value.telef2,
    }
}
