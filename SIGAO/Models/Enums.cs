using System;
using System.Collections.Generic;
using System.Text;

namespace SIGAO.Models
{
    public enum GrupoSanguineo
    {
        A,
        B,
        AB,
        O
    }

    public enum FactorRh
    {
        POSITIVO,
        NEGATIVO
    }

    public enum TipoOrgano
    {
        RIÑON,
        HIGADO,
        CORAZON,
        PULMON,
        PANCREAS,
        INTESTINO
    }

    public enum EstadoViabilidad
    {
        DISPONIBLE,
        EN_ASIGNACION,
        ASIGNADO,
        EN_TRANSITO,
        IMPLANTADO,
        DESCARTADO
    }

    public enum EstadoAsignacion
    {
        PENDIENTE,
        NOTIFICADO,
        ACEPTADO,
        RECHAZADO,
        EXPIRADO_TIMEOUT
    }
}
