using System;

namespace Tarea__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Contadores y acumuladores
            int cantOperarios = 0, cantTecnicos = 0, cantProfesionales = 0;
            double acumOperarios = 0, acumTecnicos = 0, acumProfesionales = 0;

            string continuar;

            do
            {
                Console.WriteLine("\n--- Registro de Empleado ---");

                // Solicita cédula
                Console.Write("Cédula: ");
                string cedula = Console.ReadLine();

                // Solicita nombre
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                // Solicita tipo de empleado
                int tipo;
                do
                {
                    Console.Write("Tipo de Empleado (1-Operario, 2-Técnico, 3-Profesional): ");
                } while (!int.TryParse(Console.ReadLine(), out tipo) || tipo < 1 || tipo > 3);

                // Solicita horas trabajadas
                double horas;
                do
                {
                    Console.Write("Cantidad de horas laboradas: ");
                } while (!double.TryParse(Console.ReadLine(), out horas) || horas < 0);

                // Solicita precio por hora
                double precioHora;
                do
                {
                    Console.Write("Precio por hora: ");
                } while (!double.TryParse(Console.ReadLine(), out precioHora) || precioHora <= 0);

                // Cálculo salario ordinario
                double salarioOrdinario = horas * precioHora;
                double aumento = 0;

                // Determinar aumento
                switch (tipo)
                {
                    case 1:
                        aumento = salarioOrdinario * 0.15; // 15% operarios
                        cantOperarios++;
                        acumOperarios += (salarioOrdinario + aumento) * (1 - 0.0917);
                        break;

                    case 2:
                        aumento = salarioOrdinario * 0.10; // 10% técnicos
                        cantTecnicos++;
                        acumTecnicos += (salarioOrdinario + aumento) * (1 - 0.0917);
                        break;

                    case 3:
                        aumento = salarioOrdinario * 0.05; // 5% profesionales
                        cantProfesionales++;
                        acumProfesionales += (salarioOrdinario + aumento) * (1 - 0.0917);
                        break;
                }

                // Cálculos adicionales
                double salarioBruto = salarioOrdinario + aumento;
                double deduccion = salarioBruto * 0.0917;
                double salarioNeto = salarioBruto - deduccion;

                // Mostrar detalle del empleado
                Console.WriteLine("\n--- Detalle de Empleado ---");
                Console.WriteLine($"Cédula: {cedula}");
                Console.WriteLine($"Nombre: {nombre}");
                Console.WriteLine($"Tipo Empleado: {tipo}");
                Console.WriteLine($"Salario por Hora: {precioHora}");
                Console.WriteLine($"Cantidad de Horas: {horas}");
                Console.WriteLine($"Salario Ordinario: {salarioOrdinario}");
                Console.WriteLine($"Aumento: {aumento}");
                Console.WriteLine($"Salario Bruto: {salarioBruto}");
                Console.WriteLine($"Deducción CCSS (9.17%): {deduccion}");
                Console.WriteLine($"Salario Neto: {salarioNeto}");

                // Preguntar si desea continuar
                Console.Write("\n¿Desea ingresar otro empleado? (s/n): ");
                continuar = Console.ReadLine().ToLower();

            } while (continuar == "s");

            // Estadísticas finales
            Console.WriteLine("\n--- Estadísticas Finales ---");

            Console.WriteLine($"1) Cantidad Empleados Tipo Operarios: {cantOperarios}");
            Console.WriteLine($"2) Acumulado Salario Neto para Operarios: {acumOperarios}");
            Console.WriteLine($"3) Promedio Salario Neto para Operarios: {(cantOperarios > 0 ? acumOperarios / cantOperarios : 0)}");

            Console.WriteLine($"4) Cantidad Empleados Tipo Técnico: {cantTecnicos}");
            Console.WriteLine($"5) Acumulado Salario Neto para Técnicos: {acumTecnicos}");
            Console.WriteLine($"6) Promedio Salario Neto para Técnicos: {(cantTecnicos > 0 ? acumTecnicos / cantTecnicos : 0)}");

            Console.WriteLine($"7) Cantidad Empleados Tipo Profesional: {cantProfesionales}");
            Console.WriteLine($"8) Acumulado Salario Neto para Profesionales: {acumProfesionales}");
            Console.WriteLine($"9) Promedio Salario Neto para Profesionales: {(cantProfesionales > 0 ? acumProfesionales / cantProfesionales : 0)}");

            Console.WriteLine("\n--- Fin del Programa ---");
        }
    }
}
