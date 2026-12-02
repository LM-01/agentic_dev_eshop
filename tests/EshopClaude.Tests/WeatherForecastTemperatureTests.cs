using ApiForecast = global::WeatherForecast;
using WebForecast = EshopClaude.Web.WeatherForecast;

namespace EshopClaude.Tests;

public class WeatherForecastTemperatureTests
{
    private static readonly DateOnly Date = new(2026, 1, 1);

    private static int ExpectedF(int c) =>
        (int)Math.Round(32 + c * 9.0 / 5.0, MidpointRounding.AwayFromZero);

    private static int WebF(int c) => new WebForecast(Date, c, null).TemperatureF;
    private static int ApiF(int c) => new ApiForecast(Date, c, null).TemperatureF;

    public static TheoryData<int, int> KnownPoints => new()
    {
        { 0, 32 },
        { 100, 212 },   // boiling point of water
        { -40, -40 },   // the scales intersect
        { 37, 99 },     // 98.6 rounds to 99
        { -10, 14 },
        { 20, 68 },
        { 25, 77 },
    };

    [Theory]
    [MemberData(nameof(KnownPoints))]
    public void Web_TemperatureF_MatchesKnownConversions(int c, int expectedF) =>
        Assert.Equal(expectedF, WebF(c));

    [Theory]
    [MemberData(nameof(KnownPoints))]
    public void Api_TemperatureF_MatchesKnownConversions(int c, int expectedF) =>
        Assert.Equal(expectedF, ApiF(c));

    [Fact]
    public void Web_TemperatureF_EqualsRoundedExactFormula_ForRealisticRange()
    {
        for (var c = -50; c <= 60; c++)
            Assert.True(ExpectedF(c) == WebF(c), $"{c}C: expected {ExpectedF(c)}F but got {WebF(c)}F");
    }

    [Fact]
    public void Api_TemperatureF_EqualsRoundedExactFormula_ForRealisticRange()
    {
        for (var c = -50; c <= 60; c++)
            Assert.True(ExpectedF(c) == ApiF(c), $"{c}C: expected {ExpectedF(c)}F but got {ApiF(c)}F");
    }

    [Fact]
    public void TemperatureF_IsMonotonicallyNonDecreasing()
    {
        for (var c = -50; c < 60; c++)
        {
            Assert.True(WebF(c) <= WebF(c + 1), $"Web not monotonic at {c}C");
            Assert.True(ApiF(c) <= ApiF(c + 1), $"Api not monotonic at {c}C");
        }
    }

    [Fact]
    public void WebAndApi_Agree_ForRealisticRange()
    {
        for (var c = -50; c <= 60; c++)
            Assert.True(WebF(c) == ApiF(c), $"{c}C: web={WebF(c)}F api={ApiF(c)}F");
    }
}
