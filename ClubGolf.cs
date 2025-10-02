using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba_de_Software
{
    public class EvaluateComplexFunction1
    {
        public string EvaluateComplexFunction(int handicap, string tipoMembresia, bool esTorneo, int añosAntiguedad)
        {
            string resultado = "Basico";

            // Nodo predicado 1 - if (Evaluar handicap)
            if (handicap <= 10)
            {
                // Nodo predicado 2 - if-else (Handicap élite)
                if (handicap <= 5)
                {
                    resultado = "Elite";
                }
                else
                {
                    resultado = "Avanzado";
                }

                // Nodo predicado 3 - if (Membresía premium)
                if (tipoMembresia == "Premium")
                {
                    resultado += "_Premium";
                }
            }
            else
            {
                // Nodo predicado 4 - if-else (Handicap medio vs principiante)
                if (handicap <= 20)
                {
                    resultado = "Intermedio";
                }
                else
                {
                    resultado = "Principiante";
                }
            }

            // Nodo predicado 5 - if-else (Es torneo)
            if (esTorneo)
            {
                // Nodo predicado 6 - switch (Categoría torneo por antigüedad)
                switch (añosAntiguedad)
                {
                    case int n when (n >= 10):
                        resultado += "_TorneoVIP";
                        break;
                    case int n when (n >= 5):
                        resultado += "_TorneoAvanzado";
                        break;
                    default:
                        resultado += "_TorneoRegular";
                        break;
                }
            }
            else
            {
                resultado += "_Practica";
            }

            return resultado;
        }
    }
}
