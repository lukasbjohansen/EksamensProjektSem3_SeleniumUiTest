using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System.Runtime.CompilerServices;
namespace xUnitSeleniumTests;

public class SeleniumTests
{
    private static readonly string _driverPath = "C:\\WebDrivers";
    private WebDriverWait _wait;
    string url = "http://127.0.0.1:5500/";

    [Fact]
    public void US10_AC1_ChartUsesShowsZones()
    {
        IWebDriver driver = new EdgeDriver(_driverPath);
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        driver.Navigate().GoToUrl(url);

        var chart = wait.Until(d => d.FindElement(By.Id("chart")));
        var canvas = chart.FindElement(By.TagName("canvas"));
        var zonesDrawn = chart.GetAttribute("data-zones-drawn");

        Assert.True(chart.Displayed);
        Assert.True(canvas.Displayed);
        Assert.True(canvas.Size.Width > 0&& canvas.Size.Height > 0);
        Assert.Equal("true", zonesDrawn);

        driver.Quit();
    }

    // AC2: Husejer skal kunne se, hvilke grænseværdier der anvendes
    [Fact]
    public void US10_AC2_HomeownerCanSeeHumidityThresholds()
    {
        IWebDriver driver = new EdgeDriver(_driverPath);
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

        driver.Navigate().GoToUrl(url);

        var thresholds = wait.Until(d => d.FindElement(By.Id("humidityThresholds")));

        Assert.True(thresholds.Displayed);
        Assert.Contains("60", thresholds.Text);
        Assert.Contains("70", thresholds.Text);

        driver.Quit();
    }

    [Fact]
    public void TestHighHumidity()
    {
        IWebDriver driver = new ChromeDriver();


        driver.Navigate().GoToUrl(url);

        Thread.Sleep(1000);

        IWebElement humidityElement =
            driver.FindElement(By.Id("humidity"));

        string humidityText = humidityElement.Text.Replace("%", "").Trim();

        double humidity =
            double.Parse(humidityText);

        Assert.True(
            humidity > 70,
            "Luftfugtigheden er ikke over 70 %"
        );

        driver.Quit();
    }

    [Fact]
    public void TestHighHumidityDuration()
    {
        IWebDriver driver = new ChromeDriver();


        driver.Navigate().GoToUrl(url);

        Thread.Sleep(1000);


        IWebElement duration =
            driver.FindElement(By.Id("humidityDuration"));

        int minutes = int.Parse(
        duration.Text.Replace(" minutter", "")
        );

        Assert.True(minutes >= 10);

        driver.Quit();
    }

    [Fact]
    public void TestHumidityReturnsToNormal()
    {
        IWebDriver driver = new ChromeDriver();


        driver.Navigate().GoToUrl(url);

        Thread.Sleep(1000);


        IWebElement status =
            driver.FindElement(By.Id("humidityStatus"));

        Assert.Equal("Luftfugtigheden er normal", status.Text);

        driver.Quit();
    }
}
