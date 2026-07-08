using System;

namespace SIGAO.Models
{
    public class ReceptorScore
    {
        public Guid IdPaciente { get; set; }
        public double ScoreTotal { get; set; }
        public int Ranking { get; set; }
        public string? Justificacion { get; set; }
    }
}
