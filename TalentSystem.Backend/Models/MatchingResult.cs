using System.ComponentModel.DataAnnotations.Schema; 

namespace TalentSystem.Models
{
    public class MatchingResult
    {
        public int ColaboradorID { get; set; }

        public string NombreCompleto { get; set; }

        public decimal PorcentajeMatching { get; set; }

        public int SkillsCumplidos { get; set; }

        public int TotalSkillsVacante { get; set; }

        public int PuntuacionDominio { get; set; }
    }
}
