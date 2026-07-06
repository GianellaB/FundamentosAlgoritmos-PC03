using System;

namespace FundamentosAlgoritmos.Ejercicios
{
    public class CalculadoraSLA
    {
        const int HORA_INICIO = 9;
        const int HORA_FIN = 17;
        const double LIMITE_HORAS = 8.0;

        public static void CalcularSLA(DateTime fechaCreacion, DateTime fechaResolucion)
        {
            Console.WriteLine($"Creación: {fechaCreacion:yyyy-MM-dd HH:mm} ({ObtenerNombreDia(fechaCreacion)} {fechaCreacion:hh tt})");
            Console.WriteLine($"Resolución: {fechaResolucion:yyyy-MM-dd HH:mm} ({ObtenerNombreDia(fechaResolucion)} {fechaResolucion:hh tt})");

            double horasLaborales = CalcularHorasLaborales(fechaCreacion, fechaResolucion);
            string detalleHoras = ObtenerDetalleHoras(fechaCreacion, fechaResolucion);
            
            string estado = horasLaborales < LIMITE_HORAS ? "Cumplido" : "Incumplido";
            
            Console.WriteLine($"Salida: {estado} (Horas laborales: {detalleHoras} = {horasLaborales:F0}h).");
        }

        static double CalcularHorasLaborales(DateTime inicio, DateTime fin)
        {
            if (inicio >= fin)
                return 0;

            double horasTotales = 0;
            DateTime fechaActual = AjustarInicio(inicio);

            while (fechaActual < fin)
            {
                if (EsFinDeSemana(fechaActual))
                {
                    fechaActual = SiguienteDiaLaboral(fechaActual);
                    fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_INICIO, 0, 0);
                    continue;
                }

                DateTime finDia = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_FIN, 0, 0);
                DateTime finActual = fin < finDia ? fin : finDia;

                horasTotales += (finActual - fechaActual).TotalHours;

                if (finActual == fin)
                    break;

                fechaActual = SiguienteDiaLaboral(fechaActual);
                fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_INICIO, 0, 0);
            }

            return Math.Round(horasTotales, 0);
        }

        static string ObtenerDetalleHoras(DateTime inicio, DateTime fin)
        {
            if (inicio >= fin)
                return "0h";

            string detalle = "";
            DateTime fechaActual = AjustarInicio(inicio);
            int contador = 0;

            while (fechaActual < fin)
            {
                if (EsFinDeSemana(fechaActual))
                {
                    fechaActual = SiguienteDiaLaboral(fechaActual);
                    fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_INICIO, 0, 0);
                    continue;
                }

                DateTime finDia = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_FIN, 0, 0);
                DateTime finActual = fin < finDia ? fin : finDia;

                double horasDia = (finActual - fechaActual).TotalHours;
                
                if (horasDia > 0)
                {
                    if (contador > 0)
                        detalle += " + ";
                    
                    detalle += $"{horasDia:F0}h el {ObtenerNombreDia(fechaActual).ToLower()}";
                    contador++;
                }

                if (finActual == fin)
                    break;

                fechaActual = SiguienteDiaLaboral(fechaActual);
                fechaActual = new DateTime(fechaActual.Year, fechaActual.Month, fechaActual.Day, HORA_INICIO, 0, 0);
            }

            return detalle;
        }

        static DateTime AjustarInicio(DateTime fecha)
        {
            if (EsFinDeSemana(fecha))
                return new DateTime(SiguienteDiaLaboral(fecha).Year, SiguienteDiaLaboral(fecha).Month, SiguienteDiaLaboral(fecha).Day, HORA_INICIO, 0, 0);

            if (fecha.Hour < HORA_INICIO)
                return new DateTime(fecha.Year, fecha.Month, fecha.Day, HORA_INICIO, 0, 0);
            
            if (fecha.Hour >= HORA_FIN)
                return new DateTime(SiguienteDiaLaboral(fecha).Year, SiguienteDiaLaboral(fecha).Month, SiguienteDiaLaboral(fecha).Day, HORA_INICIO, 0, 0);

            return fecha;
        }

        static bool EsFinDeSemana(DateTime fecha)
        {
            return fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday;
        }

        static DateTime SiguienteDiaLaboral(DateTime fecha)
        {
            DateTime siguiente = fecha.AddDays(1);
            while (EsFinDeSemana(siguiente))
            {
                siguiente = siguiente.AddDays(1);
            }
            return siguiente;
        }

        static string ObtenerNombreDia(DateTime fecha)
        {
            switch (fecha.DayOfWeek)
            {
                case DayOfWeek.Monday: return "Lunes";
                case DayOfWeek.Tuesday: return "Martes";
                case DayOfWeek.Wednesday: return "Miércoles";
                case DayOfWeek.Thursday: return "Jueves";
                case DayOfWeek.Friday: return "Viernes";
                case DayOfWeek.Saturday: return "Sábado";
                case DayOfWeek.Sunday: return "Domingo";
                default: return fecha.DayOfWeek.ToString();
            }
        }
    }
}