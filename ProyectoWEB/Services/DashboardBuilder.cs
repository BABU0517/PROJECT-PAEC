using ProyectoWEB.Models;

namespace ProyectoWEB.Services;

/// <summary>
/// Calcula los indicadores del Dashboard a partir de los registros guardados en la BD.
/// Reglas:
///  - Bimestre = los dos meses naturales que terminan en el mes del último registro.
///  - Litros recolectados = movimiento 1; enviados al huerto = movimiento 2.
///  - Días = días distintos con al menos una recolección en el mes.
///  - Promedio diario = total / días; promedio semanal = promedio diario × 5 (semana escolar).
/// </summary>
public static class DashboardBuilder
{
    public const byte MovimientoRecoleccion = 1;
    public const byte MovimientoHuerto = 2;
    private const int DiasPorSemana = 5;

    private static readonly string[] Meses =
    {
        "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
        "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
    };

    private static readonly string[] MesesCortos =
    {
        "ene", "feb", "mar", "abr", "may", "jun", "jul", "ago", "sep", "oct", "nov", "dic"
    };

    public static DashboardViewModel Construir(IReadOnlyList<RegistroAguaDto> registros)
    {
        var vm = new DashboardViewModel();
        if (registros.Count == 0) return vm;

        var ultima = registros.Max(r => r.FechaRegistro);
        vm.UltimoRegistro = ultima;
        vm.Ultimos = registros
            .OrderByDescending(r => r.FechaRegistro).ThenByDescending(r => r.Clave)
            .Take(10).ToList();

        var finMes = new DateTime(ultima.Year, ultima.Month, 1);
        var inicioMes = finMes.AddMonths(-1);
        var inicioBimestre = inicioMes;
        var finBimestre = finMes.AddMonths(1); // exclusivo

        var delBimestre = registros
            .Where(r => r.FechaRegistro >= inicioBimestre && r.FechaRegistro < finBimestre)
            .ToList();

        foreach (var inicio in new[] { inicioMes, finMes })
        {
            var fin = inicio.AddMonths(1);
            var recolecciones = delBimestre
                .Where(r => r.ClaveMovimiento == MovimientoRecoleccion
                            && r.FechaRegistro >= inicio && r.FechaRegistro < fin)
                .ToList();
            vm.Meses.Add(ResumirMes($"{Meses[inicio.Month - 1]} {inicio.Year}", recolecciones));
        }

        var todasRecolecciones = delBimestre.Where(r => r.ClaveMovimiento == MovimientoRecoleccion).ToList();
        vm.Total = ResumirMes("Total bimestre", todasRecolecciones);
        vm.TotalRecolectado = todasRecolecciones.Sum(r => r.CantidadLitros);
        vm.TotalHuerto = delBimestre.Where(r => r.ClaveMovimiento == MovimientoHuerto).Sum(r => r.CantidadLitros);

        vm.EjeMaximo = EjeMaximo(vm.Meses.Max(m => m.TotalLitros));
        vm.Semanas = AgruparPorSemana(delBimestre);
        return vm;
    }

    private static ResumenMensual ResumirMes(string nombre, List<RegistroAguaDto> recolecciones)
    {
        var total = recolecciones.Sum(r => r.CantidadLitros);
        var dias = recolecciones.Select(r => r.FechaRegistro.Date).Distinct().Count();
        var diario = dias == 0 ? 0 : (double)total / dias;
        return new ResumenMensual
        {
            Mes = nombre,
            Dias = dias,
            TotalLitros = total,
            PromedioDiario = diario,
            PromedioSemanal = diario * DiasPorSemana
        };
    }

    private static List<ResumenSemanal> AgruparPorSemana(List<RegistroAguaDto> registros)
    {
        var semanas = new List<ResumenSemanal>();
        if (registros.Count == 0) return semanas;

        var primera = InicioDeSemana(registros.Min(r => r.FechaRegistro).Date);
        var ultima = InicioDeSemana(registros.Max(r => r.FechaRegistro).Date);
        var n = 1;
        for (var lunes = primera; lunes <= ultima; lunes = lunes.AddDays(7), n++)
        {
            var siguienteLunes = lunes.AddDays(7);
            var enSemana = registros.Where(r => r.FechaRegistro >= lunes && r.FechaRegistro < siguienteLunes).ToList();
            semanas.Add(new ResumenSemanal
            {
                Etiqueta = $"Semana {n} ({EtiquetaRango(lunes, siguienteLunes.AddDays(-1))})",
                Recolectados = enSemana.Where(r => r.ClaveMovimiento == MovimientoRecoleccion).Sum(r => r.CantidadLitros),
                Huerto = enSemana.Where(r => r.ClaveMovimiento == MovimientoHuerto).Sum(r => r.CantidadLitros)
            });
        }
        return semanas;
    }

    private static DateTime InicioDeSemana(DateTime dia)
    {
        var desplazamiento = ((int)dia.DayOfWeek + 6) % 7; // lunes = 0
        return dia.AddDays(-desplazamiento);
    }

    private static string EtiquetaRango(DateTime desde, DateTime hasta) =>
        desde.Month == hasta.Month
            ? $"{desde.Day}-{hasta.Day} {MesesCortos[hasta.Month - 1]}"
            : $"{desde.Day} {MesesCortos[desde.Month - 1]}-{hasta.Day} {MesesCortos[hasta.Month - 1]}";

    /// <summary>Redondea hacia arriba a un valor divisible entre 6 (6 marcas en el eje) con 2 cifras significativas.</summary>
    private static int EjeMaximo(int maximo)
    {
        if (maximo <= 0) return 6;
        var paso = (int)Math.Ceiling(maximo / 6.0);
        var magnitud = (int)Math.Pow(10, (int)Math.Floor(Math.Log10(paso)));
        var unidad = Math.Max(1, magnitud / 10);
        paso = (int)Math.Ceiling((double)paso / unidad) * unidad;
        return paso * 6;
    }
}
