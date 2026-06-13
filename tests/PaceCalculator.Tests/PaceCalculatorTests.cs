using Xunit;
using Calc = PaceCalculator.PaceCalculator;

namespace PaceCalculator.Tests;

public class PaceCalculatorTests
{
    // Teste 1: Calcular o pace exato para 10 km em 50 minutos (= 5:00 min/km).
    [Fact]
    public void CalculatePace_For10kmIn50min_Returns5MinPerKm()
    {
        var pace = Calc.CalculatePace(
            distanceKm: 10, totalTime: TimeSpan.FromMinutes(50));

        Assert.Equal(TimeSpan.FromMinutes(5), pace);
    }

    // Teste 2: Projetar o tempo de conclusão de 18 km com pace de 5:30 (= 1:39:00).
    [Fact]
    public void PredictFinishTime_For18kmAt5min30Pace_Returns1h39min()
    {
        var pace = new TimeSpan(0, 5, 30);

        var finish = Calc.PredictFinishTime(
            distanceKm: 18, pacePerKm: pace);

        Assert.Equal(new TimeSpan(1, 39, 0), finish);
    }

    // Teste 3: Lançar exceção quando a distância for zero ou negativa.
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void CalculatePace_WithNonPositiveDistance_Throws(double distanceKm)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Calc.CalculatePace(
                distanceKm, TimeSpan.FromMinutes(50)));
    }

    // Teste 4: Converter pace (min/km) em velocidade (km/h): 5:00 min/km = 12 km/h.
    [Fact]
    public void PaceToSpeedKmh_For5MinPerKm_Returns12Kmh()
    {
        var speed = Calc.PaceToSpeedKmh(
            TimeSpan.FromMinutes(5));

        Assert.Equal(12.0, speed, precision: 6);
    }

    // Teste 5: Formatar a saída de tempo no padrão hh:mm:ss.
    [Theory]
    [InlineData(0, 0, 0, "00:00:00")]
    [InlineData(1, 39, 0, "01:39:00")]
    [InlineData(2, 5, 9, "02:05:09")]
    [InlineData(26, 0, 0, "26:00:00")] // mais de 24h: horas não "viram" dias.
    public void FormatTime_ProducesHhMmSs(int hours, int minutes, int seconds, string expected)
    {
        var time = new TimeSpan(hours, minutes, seconds);

        Assert.Equal(expected, Calc.FormatTime(time));
    }
}
