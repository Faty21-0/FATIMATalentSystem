using TalentSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace TalentSystem.Services
{
    public class MatchingService
    {
        public MatchResult CalcularMatchColaborador(
            int colaboradorId,
            string colaboradorNombre,
            List<SkillRequerido> vacanteSkills,
            List<SkillColaborador> colaboradorSkills)
        {
            double puntajeTotalAcumulado = 0;
            double maximoPuntajePosible = vacanteSkills.Count * 100;

            foreach (var reqSkill in vacanteSkills)
            {
                var colSkill = colaboradorSkills
                    .FirstOrDefault(s => s.Nombre.Equals(reqSkill.Nombre, System.StringComparison.OrdinalIgnoreCase));

                if (colSkill != null)
                {
                    puntajeTotalAcumulado += CalcularPuntuacionSkill(reqSkill.NivelDeseado, colSkill.NivelDominio);
                }
                else
                {
                    puntajeTotalAcumulado += 0;
                }
            }

            double matchPorcentaje = 0;
            if (maximoPuntajePosible > 0)
            {
                matchPorcentaje = (puntajeTotalAcumulado / maximoPuntajePosible) * 100;
            }

            return new MatchResult
            {
                ColaboradorId = colaboradorId,
                ColaboradorNombre = colaboradorNombre,
                MatchPorcentaje = matchPorcentaje
            };
        }

        private double CalcularPuntuacionSkill(Nivel deseado, Nivel dominio)
        {
            int diff = (int)dominio - (int)deseado;

            if (diff >= 0)
            {
                return 100;
            }
            else if (diff == -1)
            {
                return 75;
            }
            else if (diff == -2)
            {
                return 50;
            }
            else
            {
                return 25;
            }
        }
    }
}