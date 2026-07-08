using System;
using System.Collections.Generic;
using SIGAO.Controllers;
using SIGAO.Models;

namespace SIGAO.Views
{
    public class UI_PanelAsignacion
    {
        private readonly AsignacionIAController _controller;

        public UI_PanelAsignacion()
        {
            _controller = new AsignacionIAController();
        }

        public void IniciarProcesamientoAsignacion(Guid idOrgano)
        {
            Console.WriteLine("UI: Iniciando proceso de asignación inteligente en la plataforma...");

            var responseJson = _controller.PostStartAsignacion(idOrgano);

            RenderizarTernaYAlertasRegresivas(responseJson);
        }

        private void RenderizarTernaYAlertasRegresivas(Dictionary<string, object> data)
        {
            Console.WriteLine($"UI: Transacción registrada exitosamente. ID Asignación: {data["idAsignacion"]}");
            Console.WriteLine($"UI: Estado de la transacción: {data["estadoAsignacion"]}");
            Console.WriteLine("UI: --- PODIO DE CANDIDATOS COMPATIBLES CALCULADOS POR IA ---");

            var terna = (List<ReceptorScore>)data["ternaPrioritaria"];
            foreach (var r in terna)
            {
                Console.WriteLine($"[Puesto {r.Ranking}] - Paciente: {r.IdPaciente} | Score: {r.ScoreTotal}% | Razón: {r.Justificacion}");
            }
        }
    }
}