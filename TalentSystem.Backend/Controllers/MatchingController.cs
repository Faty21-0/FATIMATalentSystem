using Microsoft.AspNetCore.Mvc;
using TalentSystem.Models;
using TalentSystem.Services;
using System.Collections.Generic;
using System.Linq; 

[Route("api/[controller]")]
[ApiController]
public class MatchingController : ControllerBase
{
    private readonly MatchingService _matchingService = new MatchingService();

    [HttpGet("candidatos/{vacanteId}")]
    public ActionResult<IEnumerable<MatchResult>> BuscarCandidatosInternos(int vacanteId)
    {
        var vacanteSkills = GetVacanteData(vacanteId);
        var todosColaboradores = GetColaboradoresData();

        var resultados = new List<MatchResult>();

        foreach (var colab in todosColaboradores)
        {
            var match = _matchingService.CalcularMatchColaborador(
                colab.Item1,    
                colab.Item2,    
                vacanteSkills,
                colab.Item3); 

            resultados.Add(match);
        }

        var candidatosOrdenados = resultados.OrderByDescending(r => r.MatchPorcentaje).ToList();

        return Ok(candidatosOrdenados);
    }

    private List<SkillRequerido> GetVacanteData(int id)
    {
        var skills = new List<SkillRequerido>
        {
            new SkillRequerido { Nombre = "Python", NivelDeseado = Nivel.Experto },
            new SkillRequerido { Nombre = "SQL", NivelDeseado = Nivel.Intermedio },
            new SkillRequerido { Nombre = "Comunicacion", NivelDeseado = Nivel.Basico }
        };

        return skills;
    }

    private List<(int Id, string Nombre, List<SkillColaborador> SkillsDisponibles)> GetColaboradoresData()
    {
        return new List<(int, string, List<SkillColaborador>)>
        {
            (1, "Juan Perez", new List<SkillColaborador> {
                new SkillColaborador { Nombre = "Python", NivelDominio = Nivel.Avanzado },
                new SkillColaborador { Nombre = "SQL", NivelDominio = Nivel.Intermedio },
                new SkillColaborador { Nombre = "Comunicacion", NivelDominio = Nivel.Maestro }
            }),

            (2, "Maria Lopez", new List<SkillColaborador> {
                new SkillColaborador { Nombre = "C#", NivelDominio = Nivel.Experto },
                new SkillColaborador { Nombre = "SQL", NivelDominio = Nivel.Basico },
                new SkillColaborador { Nombre = "Inglés", NivelDominio = Nivel.Avanzado }
            })
        };
    }
}