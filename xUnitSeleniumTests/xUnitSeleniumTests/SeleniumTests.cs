using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System.Runtime.CompilerServices;
namespace xUnitSeleniumTests;

public class SeleniumTestsFixture : IDisposable
{
    private enum BrowserType
    {
        Chrome,
        Firefox,
        Edge
    }
    public IWebDriver Driver { get; private set; }
    private const string _driverPath = "C:\\WebDrivers";
    private BrowserType _browserToUse = BrowserType.Firefox;
    public SeleniumTestsFixture()
    {
        switch(_browserToUse)
        {
            case BrowserType.Chrome:
                Driver = new ChromeDriver(_driverPath);
                break;
            case BrowserType.Firefox:
                Driver = new FirefoxDriver(_driverPath);
                break;
            case BrowserType.Edge:
                Driver = new EdgeDriver(_driverPath);
                break;
            default:
                throw new ArgumentException("Invalid browser type");
        }
    }
    public void Dispose()
    {
        Driver.Quit();
    }
}
public class SeleniumTests : IClassFixture<SeleniumTestsFixture>
{    
    private readonly SeleniumTestsFixture _fixture;
    private const string _url = "https://lukasbjohansen.dk/sem3proj/";
    public SeleniumTests(SeleniumTestsFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void US10_AC1_ChartUsesShowsZones()
    {
        WebDriverWait wait = new WebDriverWait(_fixture.Driver, TimeSpan.FromSeconds(10));

        _fixture.Driver.Navigate().GoToUrl(_url);

        var chart = wait.Until(d => d.FindElement(By.Id("chart")));
        var canvas = chart.FindElement(By.TagName("canvas"));
        var zonesDrawn = chart.GetAttribute("data-zones-drawn");

        Assert.True(chart.Displayed);
        Assert.True(canvas.Displayed);
        Assert.True(canvas.Size.Width > 0&& canvas.Size.Height > 0);
        Assert.Equal("true", zonesDrawn);
    }

    // AC2: Husejer skal kunne se, hvilke grænseværdier der anvendes
    [Fact]
    public void US10_AC2_HomeownerCanSeeHumidityThresholds()
    {
        WebDriverWait wait = new WebDriverWait(_fixture.Driver, TimeSpan.FromSeconds(10));

        _fixture.Driver.Navigate().GoToUrl(_url);

        var thresholds = wait.Until(d => d.FindElement(By.Id("humidityThresholds")));

        Assert.True(thresholds.Displayed);
        Assert.Contains("60", thresholds.Text);
        Assert.Contains("70", thresholds.Text);
    }

    [Fact]
    public void TestHighHumidity()
    {
       _fixture.Driver.Navigate().GoToUrl(_url);

        Thread.Sleep(1000);

        IWebElement humidityElement =
            _fixture.Driver.FindElement(By.Id("humidity"));

        string humidityText = humidityElement.Text.Replace("%", "").Trim();

        double humidity =
            double.Parse(humidityText);

        Assert.True(
            humidity > 70,
            "Luftfugtigheden er ikke over 70 %"
        );
    }

    [Fact]
    public void TestHumidityReturnsToNormal()
    {
        _fixture.Driver.Navigate().GoToUrl(_url);

        Thread.Sleep(1000);


        IWebElement status =
            _fixture.Driver.FindElement(By.Id("humidityStatus"));

        Assert.Equal("Luftfugtigheden er normal", status.Text);
    }
}
