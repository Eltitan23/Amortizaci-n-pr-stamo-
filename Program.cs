using System;
using Spectre.Console;

class Program
{
    static void Main()
    {
        AnsiConsole.MarkupLine("[bold blue]CALCULADORA DE AMORTIZACIÓN DE PRÉSTAMOS[/]");
        AnsiConsole.WriteLine();

        // Entrada de datos
        decimal montoPrestamo = AnsiConsole.Ask<decimal>("Ingrese el [green]monto del préstamo[/]:");
        decimal tasaAnual = AnsiConsole.Ask<decimal>("Ingrese la [green]tasa de interés anual (%) [/]:");
        int plazoMeses = AnsiConsole.Ask<int>("Ingrese el [green]plazo en meses[/]:");

        // Conversión de tasa anual a mensual
        decimal tasaMensual = (tasaAnual / 100m) / 12m;

        // Cálculo de cuota fija
        decimal cuota;

        if (tasaMensual == 0)
        {
            cuota = montoPrestamo / plazoMeses;
        }
        else
        {
            double i = (double)tasaMensual;
            double potencia = Math.Pow(1 + i, plazoMeses);

            cuota = montoPrestamo *
                    (decimal)((i * potencia) / (potencia - 1));
        }

        cuota = Math.Round(cuota, 2);

        // Crear tabla
        var tabla = new Table();

        tabla.Border(TableBorder.Rounded);
        tabla.AddColumn("No. Cuota");
        tabla.AddColumn("Pago de Cuota");
        tabla.AddColumn("Interés");
        tabla.AddColumn("Abono Capital");
        tabla.AddColumn("Saldo");

        decimal saldo = montoPrestamo;

        for (int mes = 1; mes <= plazoMeses; mes++)
        {
            decimal interes = Math.Round(saldo * tasaMensual, 2);
            decimal abonoCapital = Math.Round(cuota - interes, 2);
            saldo = Math.Round(saldo - abonoCapital, 2);

            if (saldo < 0)
                saldo = 0;

            tabla.AddRow(
                mes.ToString(),
                cuota.ToString("N2"),
                interes.ToString("N2"),
                abonoCapital.ToString("N2"),
                saldo.ToString("N2")
            );
        }

        AnsiConsole.Write(tabla);
    }
}
