namespace TalentSystem.Models
{
    public enum Nivel
    {
        Basico = 1,
        Intermedio = 2,
        Avanzado = 3,
        Experto = 4,
        Maestro = 5
    }

    public class SkillRequerido
    {
        public string Nombre { get; set; } 
        public Nivel NivelDeseado { get; set; } 
    }

    public class SkillColaborador
    {
        public string Nombre { get; set; } 
        public Nivel NivelDominio { get; set; } 
    }

    public class MatchResult
    {
        public int ColaboradorId { get; set; }
        public string ColaboradorNombre { get; set; }
        public double MatchPorcentaje { get; set; }
    }
}