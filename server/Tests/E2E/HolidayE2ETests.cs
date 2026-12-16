using Microsoft.Playwright;

namespace E2E;

public class HolidayE2ETests : IAsyncLifetime
{
    private readonly string _baseUrl = Environment.GetEnvironmentVariable("E2E_BASE_URL")
                                       ?? "https://business-esbjerg-holiday-client-examproj.fly.dev";

    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private IPage _page = null!;

    public async Task InitializeAsync()
    {
        Microsoft.Playwright.Program.Main(["install", "chromium"]);
        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync();
        _page = await _browser.NewPageAsync();
        _page.SetDefaultTimeout(30000);
        Assertions.SetDefaultExpectTimeout(30000);
    }

    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    private static string Env(string name) =>
        Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"{name} is not set.");

    private async Task Login(string username, string password)
    {
        await _page.GotoAsync(_baseUrl + "/login");
        await _page.GetByLabel("Username").FillAsync(username);
        await _page.GetByLabel("Password").FillAsync(password);
        await _page.GetByRole(AriaRole.Button, new() { Name = "Login" }).ClickAsync();
    }

    [Fact]
    public async Task Login_WrongPassword_ShowsError()
    {
        await Login(Env("E2E_EMPLOYEE_USER"), "wrong-password");

        await Assertions.Expect(_page.GetByText("Invalid username or password.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Employee_LogsIn_SeesBalance()
    {
        await Login(Env("E2E_EMPLOYEE_USER"), Env("E2E_EMPLOYEE_PASSWORD"));

        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "My holiday" })).ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByText("Weeks 1-5 available")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Employee_CannotOpenAccountingPage()
    {
        await Login(Env("E2E_EMPLOYEE_USER"), Env("E2E_EMPLOYEE_PASSWORD"));
        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "My holiday" })).ToBeVisibleAsync();

        await _page.GotoAsync(_baseUrl + "/accounting");

        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Accounting" })).Not.ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "My holiday" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Employee_RequestsHoliday_AndCancelsIt()
    {
        var monday = DateTime.Today.AddDays(7 * Random.Shared.Next(6, 14));
        while (monday.DayOfWeek != DayOfWeek.Monday)
            monday = monday.AddDays(1);

        await Login(Env("E2E_EMPLOYEE_USER"), Env("E2E_EMPLOYEE_PASSWORD"));
        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "My holiday" })).ToBeVisibleAsync();

        ILocator row = null!;
        for (var attempt = 0; attempt < 5; attempt++, monday = monday.AddDays(7))
        {
            await _page.GetByLabel("From").FillAsync(monday.ToString("yyyy-MM-dd"));
            await _page.GetByLabel("To").FillAsync(monday.AddDays(4).ToString("yyyy-MM-dd"));
            await _page.GetByRole(AriaRole.Button, new() { Name = "Send request" }).ClickAsync();

            row = _page.GetByRole(AriaRole.Row)
                .Filter(new() { HasText = monday.ToString("d.M.yyyy") })
                .Filter(new() { HasText = "Pending" });
            var error = _page.Locator(".text-error");
            await Assertions.Expect(row.Or(error)).ToBeVisibleAsync();
            if (await row.IsVisibleAsync())
                break;
        }

        await Assertions.Expect(row).ToBeVisibleAsync();
        await row.GetByRole(AriaRole.Button, new() { Name = "Cancel" }).ClickAsync();
        await Assertions.Expect(row).Not.ToBeVisibleAsync();
    }

    [Fact]
    public async Task Accounting_LogsIn_SeesPendingRequests()
    {
        await Login(Env("E2E_ACCOUNTING_USER"), Env("E2E_ACCOUNTING_PASSWORD"));

        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Pending requests" })).ToBeVisibleAsync();
        await Assertions.Expect(_page.GetByRole(AriaRole.Heading, new() { Name = "Employee balances" })).ToBeVisibleAsync();
    }
}
