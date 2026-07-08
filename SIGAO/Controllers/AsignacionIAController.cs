using SIGAO.Models;
using System;
using System.Collections.Generic;
using SIGAO.Models;

namespace SIGAO.Controllers
{
    public class AsignacionIAController
    {
        private readonly ConexionDb _conexionDb;

        public AsignacionIAController()
        {
            _conexionDb = new ConexionDb();
        }

        public Dictionary<string, object> PostStartAsignacion(Guid idOrgano)
        {
            Organo organoActivo = new Organo(TipoOrgano.CORAZON, DateTime.UtcNow.AddHours(-2));

            List < PacienteReceptor > pacientesDesdeSql = _conexionDb.ObtenerPacientesDesdeDb();

            Asignacion nuevaAsignacion = new Asignacion();
            List<ReceptorScore> ternaGanadora = nuevaAsignacion.CalcularTernaPrioritaria(organoActivo, pacientesDesdeSql);

            organoActivo.CambiarEstado(EstadoViabilidad.EN_ASIGNACION);

            return new Dictionary<string, object>
            {
                { "idAsignacion", nuevaAsignacion.IdAsignacion },
                { "estadoAsignacion", nuevaAsignacion.GetEstado().ToString() },
                { "ternaPrioritaria", ternaGanadora }
            };
        }
    }
}