using System;
using SIGAO.Models;

namespace SIGAO.Models
{
    public class Organo
    {
        private Guid _idOrgano;
        private TipoOrgano _tipoOrgano;
        private EstadoViabilidad _estadoViabilidad;
        private DateTime _inicioIsquemia;

        public Organo(TipoOrgano tipo, DateTime inicioIsquemia)
        {
            _idOrgano = Guid.NewGuid();
            _tipoOrgano = tipo;
            _estadoViabilidad = EstadoViabilidad.DISPONIBLE;
            _inicioIsquemia = inicioIsquemia;
        }

        public Guid IdOrgano => _idOrgano;
        public EstadoViabilidad GetEstadoViabilidad() => _estadoViabilidad;

        public void CambiarEstado(EstadoViabilidad nuevoEstado)
        {
            if (VerificarTiempoIsquemia() && nuevoEstado != EstadoViabilidad.DESCARTADO)
            {
                _estadoViabilidad = EstadoViabilidad.DESCARTADO;
                throw new InvalidOperationException("Ventana crítica de isquemia fría expirada celularmente. Órgano descartado.");
            }
            _estadoViabilidad = nuevoEstado;
        }

        public bool VerificarTiempoIsquemia()
        {
            double horasTranscurridas = (DateTime.UtcNow - _inicioIsquemia).TotalHours;
            double limiteHoras = _tipoOrgano == TipoOrgano.CORAZON ? 6.0 : 24.0;
            return horasTranscurridas > limiteHoras;
        }
    }
}