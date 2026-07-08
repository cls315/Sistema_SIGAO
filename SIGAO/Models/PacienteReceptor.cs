using System;
using SIGAO.Models;

namespace SIGAO.Models
{
    public class PacienteReceptor
    {
        public Guid IdPaciente { get; private set; }
        private GrupoSanguineo _grupoSanguineo;
        private FactorRh _factorRh;
        public double ScoreUrgencia { get; private set; }
        private DateTime _fechaInscripcion;

        public PacienteReceptor(GrupoSanguineo grupo, FactorRh rh, double scoreUrgencia)
        {
            IdPaciente = Guid.NewGuid();
            _grupoSanguineo = grupo;
            _factorRh = rh;
            ScoreUrgencia = scoreUrgencia;
            _fechaInscripcion = DateTime.UtcNow;
        }

        public GrupoSanguineo GetGrupoSanguineo() => _grupoSanguineo;
        public FactorRh GetFactorRh() => _factorRh;
    }
}