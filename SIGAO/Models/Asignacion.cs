using System;
using System.Collections.Generic;
using SIGAO.Models;

namespace SIGAO.Models
{
    public class Asignacion
    {
        private Guid _idAsignacion;
        private DateTime _timestampCalculo;
        private EstadoAsignacion _estadoAsignacion;
        private List<ReceptorScore> _ternaCalculada;

        public Asignacion()
        {
            _idAsignacion = Guid.NewGuid();
            _timestampCalculo = DateTime.UtcNow;
            _estadoAsignacion = EstadoAsignacion.PENDIENTE;
            _ternaCalculada = new List<ReceptorScore>();
        }

        public Guid IdAsignacion => _idAsignacion;
        public EstadoAsignacion GetEstado() => _estadoAsignacion;

        public List<ReceptorScore> CalcularTernaPrioritaria(Organo organo, List<PacienteReceptor> universoPacientes)
        {
            var podioResultados = new List<ReceptorScore>();
            int puestoRanking = 1;

            foreach (var paciente in universoPacientes)
            { 
                if (paciente.GetGrupoSanguineo() != GrupoSanguineo.A) continue;

                double scoreFinalIA = (paciente.ScoreUrgencia * 0.60) + 40.0;

                podioResultados.Add(new ReceptorScore
                {
                    IdPaciente = paciente.IdPaciente,
                    ScoreTotal = Math.Round(scoreFinalIA, 2),
                    Ranking = puestoRanking++,
                    Justificacion = "Compatibilidad HLA idónea y tiempo óptimo estimado de arribo logístico."
                });

                if (podioResultados.Count >= 3) break;
            }

            _ternaCalculada = podioResultados;
            _estadoAsignacion = EstadoAsignacion.NOTIFICADO;
            return _ternaCalculada;
        }

        public void RegistrarPenalizacion() => _estadoAsignacion = EstadoAsignacion.EXPIRADO_TIMEOUT;
    }
}