using System;
using SIGAO.Views;
using SIGAO.Models;

namespace SIGAO
{
    class Program
    {
        static void Main(string[] args)
        {
            ConexionDb db = new ConexionDb();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("==================================================");
                Console.WriteLine("          SISTEMA SIGAO - PANEL DE CONTROL        ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Registrar nuevo paciente receptor");
                Console.WriteLine("2. Ver listado completo de pacientes (SQL)");
                Console.WriteLine("3. Ejecutar Asignación Inteligente (Motor IA)");
                Console.WriteLine("4. Salir");
                Console.WriteLine("==================================================");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine()?.Trim() ?? "";

                switch (opcion)
                {
                    case "1":
                        CargarPacienteManual(db);
                        break;

                    case "2":
                        db.ListarTodosLosPacientes();
                        break;

                    case "3":
                        Console.WriteLine("\n==================================================");
                        Console.WriteLine("  PROCESANDO ASIGNACIÓN INTELIGENTE CON LA DB...  ");
                        Console.WriteLine("==================================================");

                        UI_PanelAsignacion panelUI = new UI_PanelAsignacion();
                        Guid idOrganoPrueba = Guid.NewGuid();
                        panelUI.IniciarProcesamientoAsignacion(idOrganoPrueba);

                        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
                        Console.ReadKey();
                        break;

                    case "4":
                        continuar = false;
                        Console.WriteLine("\nCerrando el sistema SIGAO. ¡Hasta luego!");
                        break;

                    default:
                        Console.WriteLine("❌ Opción inválida. Intente de nuevo.\n");
                        break;
                }
            }
        }

        private static void CargarPacienteManual(ConexionDb db)
        {
            try
            {
                Console.WriteLine("\n--- NUEVO PACIENTE ---");
                Console.WriteLine("Ingrese Grupo Sanguíneo (A, B, AB, O):");
                string grupoInput = Console.ReadLine()?.Trim().ToUpper() ?? "";
                if (!Enum.TryParse(grupoInput, out GrupoSanguineo grupo))
                {
                    Console.WriteLine("❌ Grupo inválido.");
                    return;
                }

                Console.WriteLine("Ingrese Factor Rh (1 para POSITIVO, 2 para NEGATIVO):");
                string rhInput = Console.ReadLine()?.Trim() ?? "";
                FactorRh rh = rhInput == "2" ? FactorRh.NEGATIVO : FactorRh.POSITIVO;

                Console.WriteLine("Ingrese Score de Urgencia (0.0 a 100.0):");
                if (!double.TryParse(Console.ReadLine(), out double score) || score < 0 || score > 100)
                {
                    Console.WriteLine("❌ Score inválido.");
                    return;
                }

                db.InsertarPaciente(grupo, rh, score);
                Console.WriteLine("¡✔️ Paciente guardado en SQL Server!\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error en la carga: {ex.Message}\n");
            }
        }
    }
}