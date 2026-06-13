using System.Globalization;
using Calc = PaceCalculator.PaceCalculator;

return Cli.Run(args);

internal static class Cli
{
    public static int Run(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
        {
            PrintUsage();
            return 0;
        }

        try
        {
            return args[0].ToLowerInvariant() switch
            {
                "pace" => RunPace(args),
                "predict" => RunPredict(args),
                "speed" => RunSpeed(args),
                _ => Unknown(args[0]),
            };
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.Error.WriteLine($"Erro: {ex.Message}");
            return 1;
        }
        catch (FormatException ex)
        {
            Console.Error.WriteLine($"Entrada inválida: {ex.Message}");
            return 1;
        }
    }

    // pace <distanciaKm> <tempo hh:mm:ss | mm:ss>
    private static int RunPace(string[] args)
    {
        var distanceKm = ParseDistance(args, 1);
        var totalTime = ParseTime(args, 2);

        var pace = Calc.CalculatePace(distanceKm, totalTime);
        var speed = Calc.PaceToSpeedKmh(pace);

        Console.WriteLine($"Pace: {FormatPace(pace)} min/km");
        Console.WriteLine($"Velocidade: {speed.ToString("0.00", CultureInfo.InvariantCulture)} km/h");
        return 0;
    }

    // predict <distanciaKm> <pace mm:ss>
    private static int RunPredict(string[] args)
    {
        var distanceKm = ParseDistance(args, 1);
        var pace = ParseTime(args, 2);

        var finish = Calc.PredictFinishTime(distanceKm, pace);
        Console.WriteLine($"Tempo previsto: {Calc.FormatTime(finish)}");
        return 0;
    }

    // speed <pace mm:ss>
    private static int RunSpeed(string[] args)
    {
        var pace = ParseTime(args, 1);
        var speed = Calc.PaceToSpeedKmh(pace);
        Console.WriteLine($"Velocidade: {speed.ToString("0.00", CultureInfo.InvariantCulture)} km/h");
        return 0;
    }

    private static double ParseDistance(string[] args, int index)
    {
        if (index >= args.Length)
        {
            throw new FormatException("distância não informada (em km).");
        }

        return double.Parse(args[index], CultureInfo.InvariantCulture);
    }

    /// <summary>Aceita "hh:mm:ss", "mm:ss" ou minutos decimais ("5.5").</summary>
    private static TimeSpan ParseTime(string[] args, int index)
    {
        if (index >= args.Length)
        {
            throw new FormatException("tempo/pace não informado.");
        }

        var raw = args[index];
        var parts = raw.Split(':');

        switch (parts.Length)
        {
            case 3:
                return new TimeSpan(
                    int.Parse(parts[0], CultureInfo.InvariantCulture),
                    int.Parse(parts[1], CultureInfo.InvariantCulture),
                    int.Parse(parts[2], CultureInfo.InvariantCulture));
            case 2:
                return new TimeSpan(
                    0,
                    int.Parse(parts[0], CultureInfo.InvariantCulture),
                    int.Parse(parts[1], CultureInfo.InvariantCulture));
            case 1:
                return TimeSpan.FromMinutes(double.Parse(raw, CultureInfo.InvariantCulture));
            default:
                throw new FormatException($"formato de tempo inválido: '{raw}'.");
        }
    }

    private static string FormatPace(TimeSpan pace) =>
        $"{(int)pace.TotalMinutes}:{pace.Seconds:00}";

    private static int Unknown(string command)
    {
        Console.Error.WriteLine($"Comando desconhecido: '{command}'.");
        PrintUsage();
        return 2;
    }

    private static void PrintUsage()
    {
        Console.WriteLine(
            """
            Calculadora de Pace e Previsão de Prova

            Uso:
              pace    <distanciaKm> <tempo>     Calcula o pace (min/km) e a velocidade.
              predict <distanciaKm> <pace>      Projeta o tempo final de conclusão.
              speed   <pace>                    Converte pace (min/km) em velocidade (km/h).

            Formatos de tempo/pace aceitos: hh:mm:ss, mm:ss ou minutos decimais.

            Exemplos:
              pace 10 50:00        -> Pace: 5:00 min/km / 12.00 km/h
              predict 18 5:30      -> Tempo previsto: 01:39:00
              speed 5:00           -> Velocidade: 12.00 km/h
            """);
    }
}
