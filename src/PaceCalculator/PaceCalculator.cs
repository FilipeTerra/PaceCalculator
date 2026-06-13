using System.Globalization;

namespace PaceCalculator;

/// <summary>
/// Calculadora de pace (ritmo) de corrida e previsão de tempo de prova.
/// O pace é representado como um <see cref="TimeSpan"/> por quilômetro
/// (por exemplo, 5 minutos e 30 segundos por km).
/// </summary>
public static class PaceCalculator
{
    /// <summary>
    /// Calcula o pace (tempo por quilômetro) a partir de uma distância e de um tempo total.
    /// </summary>
    /// <param name="distanceKm">Distância percorrida, em quilômetros. Deve ser maior que zero.</param>
    /// <param name="totalTime">Tempo total da atividade. Deve ser maior que zero.</param>
    /// <returns>O pace como tempo por quilômetro.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Lançada quando a distância ou o tempo são menores ou iguais a zero.
    /// </exception>
    public static TimeSpan CalculatePace(double distanceKm, TimeSpan totalTime)
    {
        EnsurePositiveDistance(distanceKm);
        EnsurePositiveTime(totalTime);

        return totalTime / distanceKm;
    }

    /// <summary>
    /// Projeta o tempo total de conclusão de uma prova a partir de um pace e de uma distância.
    /// </summary>
    /// <param name="distanceKm">Distância da prova, em quilômetros. Deve ser maior que zero.</param>
    /// <param name="pacePerKm">Pace (tempo por quilômetro). Deve ser maior que zero.</param>
    /// <returns>O tempo total previsto para concluir a prova.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Lançada quando a distância ou o pace são menores ou iguais a zero.
    /// </exception>
    public static TimeSpan PredictFinishTime(double distanceKm, TimeSpan pacePerKm)
    {
        EnsurePositiveDistance(distanceKm);
        EnsurePositiveTime(pacePerKm);

        return pacePerKm * distanceKm;
    }

    /// <summary>
    /// Converte um pace (tempo por quilômetro) em velocidade média (km/h).
    /// </summary>
    /// <param name="pacePerKm">Pace (tempo por quilômetro). Deve ser maior que zero.</param>
    /// <returns>A velocidade média em quilômetros por hora.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Lançada quando o pace é menor ou igual a zero.
    /// </exception>
    public static double PaceToSpeedKmh(TimeSpan pacePerKm)
    {
        EnsurePositiveTime(pacePerKm);

        return 60.0 / pacePerKm.TotalMinutes;
    }

    /// <summary>
    /// Formata uma duração no padrão hh:mm:ss (com zeros à esquerda),
    /// somando as horas excedentes de eventuais dias.
    /// </summary>
    /// <param name="time">Duração a ser formatada. Não pode ser negativa.</param>
    /// <returns>A duração formatada como hh:mm:ss, por exemplo "01:39:00".</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Lançada quando a duração é negativa.
    /// </exception>
    public static string FormatTime(TimeSpan time)
    {
        if (time < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(time), time, "A duração não pode ser negativa.");
        }

        // (int)time.TotalHours preserva horas acima de 24h, ao contrário de time.Hours.
        var totalHours = (int)time.TotalHours;
        return string.Format(
            CultureInfo.InvariantCulture,
            "{0:00}:{1:00}:{2:00}",
            totalHours,
            time.Minutes,
            time.Seconds);
    }

    private static void EnsurePositiveDistance(double distanceKm)
    {
        if (distanceKm <= 0 || double.IsNaN(distanceKm))
        {
            throw new ArgumentOutOfRangeException(
                nameof(distanceKm), distanceKm, "A distância deve ser maior que zero.");
        }
    }

    private static void EnsurePositiveTime(TimeSpan time)
    {
        if (time <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(time), time, "O tempo deve ser maior que zero.");
        }
    }
}
