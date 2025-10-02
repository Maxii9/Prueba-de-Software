using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;



    namespace Prueba_de_Software
    {
        public class EvaluadorMembresiaGolfTests
        {
            private readonly EvaluateComplexFunction1 _evaluador;

            public EvaluadorMembresiaGolfTests()
            {
                _evaluador = new EvaluateComplexFunction1();
            }
        //( handicap, tipoMembresia, esTorneo, añosAntiguedad)
        [Theory]
            [InlineData(3, "Premium", true, 12, "Elite_Premium_TorneoVIP")]
            [InlineData(8, "Estandar", true, 7, "Avanzado_TorneoAvanzado")]
            [InlineData(15, "Estandar", false, 2, "Intermedio_Practica")]
            [InlineData(25, "Basica", true, 1, "Principiante_TorneoRegular")]
            [InlineData(7, "Premium", false, 4, "Avanzado_Premium_Practica")]
            [InlineData(4, "Estandar", true, 3, "Elite_TorneoRegular")]
            public void EvaluarMembresiaGolf_DiferentesEscenarios_RetornaResultadoEsperado(
                int handicap,
                string tipoMembresia,
                bool esTorneo,
                int añosAntiguedad,
                string resultadoEsperado)
            {
                // Act
                var resultado = _evaluador.EvaluateComplexFunction(handicap, tipoMembresia, esTorneo, añosAntiguedad);

                // Assert
                Assert.Equal(resultadoEsperado, resultado);
            }
        }
    }