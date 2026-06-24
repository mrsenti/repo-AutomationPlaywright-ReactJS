using Microsoft.Playwright;
using NUnit.Framework;
using OfficeOpenXml;
using System.Collections;
using System.IO;
using System.Threading.Tasks;

namespace Playwright_AutomationProcess
{
    [TestFixture]
    public class Tests
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;

        // -----------------------------
        // Setup
        // -----------------------------
        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,   // ✅ Browser visible
                SlowMo = 50
            });

            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();
        }

        // -----------------------------
        // Cleanup
        // -----------------------------
        [TearDown]
        public async Task TearDown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        // -----------------------------
        // Excel Test Data
        // -----------------------------
        public static IEnumerable<TestCaseData> EmployeeData()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;


            var file = new FileInfo("TestData/Employees.xlsx");

            if (!file.Exists)
                throw new FileNotFoundException($"Excel file not found: {file.FullName}");

            using var package = new ExcelPackage(file);
            var worksheet = package.Workbook.Worksheets[0];

            int rowCount = worksheet.Dimension.Rows;

            for (int row = 2; row <= rowCount; row++)
            {
                yield return new TestCaseData(
                    worksheet.Cells[row, 1].Text,
                    worksheet.Cells[row, 2].Text,
                    worksheet.Cells[row, 3].Text,
                    worksheet.Cells[row, 4].Text,
                    worksheet.Cells[row, 5].Text
                );
            }
        }

        // -----------------------------
        // Test
        // -----------------------------
        //[Test]
        //[TestCaseSource(nameof(EmployeeData))]
        //public async Task InsertEmployeeTest(string empNo, string empName, string empBday, string empGender, string empContact)
        //{
        //    //await _page.GotoAsync("http://localhost:3000");

        //    //await _page.FillAsync("[name='empNo']", empNo);
        //    //await _page.FillAsync("[name='empName']", empName);
        //    //await _page.FillAsync("[name='empBday']", empBday);
        //    //await _page.FillAsync("[name='empGender']", empGender);
        //    //await _page.FillAsync("[name='empContact']", empContact);

        //    //var response = await _page.RunAndWaitForResponseAsync(
        //    //    async () => await _page.ClickAsync("button:has-text('Add Employee')"),
        //    //    r => r.Url.Contains("/api/employee")
        //    //);

        //    //Assert.That(response, Is.Not.Null);
        //    //Assert.That(response.Ok, Is.True);

        //    //var json = await response.TextAsync();
        //    //TestContext.WriteLine($"Inserted: {empName} | Response: {json}");

        //    await _page.GotoAsync("http://localhost:3000/employee/new", new PageGotoOptions
        //    {
        //        WaitUntil = WaitUntilState.NetworkIdle
        //    });

        //    // Wait for first field to be visible (VERY IMPORTANT for React apps)
        //    await _page.WaitForSelectorAsync("[name='empNo']", new()
        //    {
        //        State = WaitForSelectorState.Visible
        //    });

        //    // Use Locator API (more stable than direct FillAsync)
        //    var empNoInput = _page.Locator("[name='empNo']");
        //    var empNameInput = _page.Locator("[name='empName']");
        //    var empBdayInput = _page.Locator("[name='empBday']");
        //    var empGenderInput = _page.Locator("[name='empGender']");
        //    var empContactInput = _page.Locator("[name='empContact']");

        //    // Fill form
        //    await empNoInput.FillAsync(empNo);
        //    await empNameInput.FillAsync(empName);
        //    await empBdayInput.FillAsync(empBday);
        //    await empGenderInput.FillAsync(empGender);
        //    await empContactInput.FillAsync(empContact);

        //    // Increase timeout and add network idle wait
        //    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        //    //// Click button and wait for API response
        //    //var response = await _page.RunAndWaitForResponseAsync(
        //    //    async () =>
        //    //    {
        //    //        //await _page.Locator("button[type='submit']").ClickAsync();

        //    //        // Ensure the button is visible and enabled before clicking
        //    //        var button = _page.Locator("button[type='submit']");
        //    //        //await button.WaitForElementStateAsync(ElementState.Enabled);
        //    //        await button.ClickAsync();
        //    //    },
        //    //    r => r.Url.Contains("/employee/New") && r.Request.Method == "POST",
        //    //    6000
        //    //);

        //    // Click button and wait for API response
        //    var response = await _page.RunAndWaitForResponseAsync(
        //        async () =>
        //        {
        //            // Ensure the button is visible and enabled before clicking
        //            var button = _page.Locator("button[type='submit']");
        //            await button.ClickAsync();
        //        },
        //        r => r.Url.Contains("/employee/new") && r.Request.Method == "POST"
        //    );

        //    //// Assertions
        //    //Assert.That(response, Is.Not.Null, "No API response received");
        //    //Assert.That(response.Ok, Is.True, "Employee creation failed");

        //    //// Check the HTTP status code (optional, but useful for debugging)
        //    //Assert.That(response.Status, Is.EqualTo(200), "Expected status code 200");

        //    // Log response
        //    var json = await response.TextAsync();
        //    TestContext.Out.WriteLine($"Inserted: {empName} | Response: {json}");
        //}

        //[Test]
        //[TestCaseSource(nameof(EmployeeData))]
        //[Obsolete]
        //public async Task InsertEmployeeTest(string empNo, string empName, string empBday, string empGender, string empContact)
        //{
        //    await _page.GotoAsync("http://localhost:3000/employee/new", new PageGotoOptions
        //    {
        //        WaitUntil = WaitUntilState.NetworkIdle
        //    });

        //    // Wait for first field to be visible (VERY IMPORTANT for React apps)
        //    await _page.WaitForSelectorAsync("[name='empNo']", new()
        //    {
        //        State = WaitForSelectorState.Visible
        //    });

        //    // Use Locator API (more stable than direct FillAsync)
        //    var empNoInput = _page.Locator("[name='empNo']");
        //    var empNameInput = _page.Locator("[name='empName']");
        //    var empBdayInput = _page.Locator("[name='empBday']");
        //    var empGenderInput = _page.Locator("[name='empGender']");
        //    var empContactInput = _page.Locator("[name='empContact']");

        //    // Fill form
        //    await empNoInput.FillAsync(empNo);
        //    await empNameInput.FillAsync(empName);
        //    await empBdayInput.FillAsync(empBday);
        //    await empGenderInput.FillAsync(empGender);
        //    await empContactInput.FillAsync(empContact);

        //    //// Wait for network idle before submitting the form
        //    //await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        //    //// Wait for API response after clicking the button
        //    //var response = await _page.WaitForResponseAsync(
        //    //    r => r.Url.Contains("/employee") && r.Request.Method == "POST",
        //    //    new PageWaitForResponseOptions { Timeout = 10000 }
        //    //);

        //    //// Click the submit button
        //    //await _page.Locator("button[type='submit']").ClickAsync();

        //    //// Wait for the navigation to complete (i.e., the page to redirect)
        //    //await _page.WaitForNavigationAsync(new PageWaitForNavigationOptions { WaitUntil = WaitUntilState.NetworkIdle });

        //    //// Now, wait for the response (this should happen after navigation finishes)
        //    //var response = await _page.WaitForResponseAsync(
        //    //    r => r.Url.Contains("/employee") && r.Request.Method == "POST",
        //    //    new PageWaitForResponseOptions { Timeout = 60000 }
        //    //);

        //    //// Capture the response before clicking the submit button
        //    //var responseTask = _page.WaitForResponseAsync(r => r.Url.Contains("/employee/new") && r.Request.Method == "POST");

        //    //// Click the submit button
        //    //await _page.Locator("button[type='submit']").ClickAsync();

        //    //// Wait for the response (this can be after form submission, before redirect)
        //    //var response = await responseTask;

        //    //// First, click the submit button
        //    //await _page.Locator("button[type='cancel']").ClickAsync();

        //    //// Wait for the page to navigate to the home page (or a different URL)
        //    //await _page.WaitForNavigationAsync(new PageWaitForNavigationOptions
        //    //{
        //    //    WaitUntil = WaitUntilState.NetworkIdle
        //    //});

        //    //// After the redirect, you can now check the API response or other behaviors
        //    //var response = await _page.WaitForResponseAsync(
        //    //    r => r.Url.Contains("/") && r.Request.Method == "GET",
        //    //    new PageWaitForResponseOptions { Timeout = 60000 }
        //    //);

        //    //// Wait for the response before clicking the button
        //    //var response = await _page.WaitForResponseAsync(
        //    //    r => r.Url.Contains("/employee") && r.Request.Method == "POST",
        //    //    new PageWaitForResponseOptions { Timeout = 10000 } // Timeout for the response
        //    //);

        //    //// Click the cancel button
        //    //await _page.Locator("button.btn.btn-secondary.btn-sm").ClickAsync();

        //    //// Check if response is successful
        //    //Assert.That(response.Status, Is.EqualTo(200), "Expected status code 200");

        //    //// Log response
        //    //var json = await response.TextAsync();
        //    //TestContext.Out.WriteLine($"Inserted: {empName} | Response: {json}");


        //    // Wait for network idle (ensure no background requests are in progress)
        //    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        //    // Start capturing the response for the POST request before clicking the submit button
        //    var responseTask = _page.WaitForResponseAsync(
        //        r => r.Url.Contains("/employee") && r.Request.Method == "POST",
        //        new PageWaitForResponseOptions { Timeout = 10000 } // Wait up to 10 seconds
        //    );

        //    // Click the submit button (which triggers the POST request)
        //    await _page.Locator("button[type='submit']").ClickAsync();

        //    // Wait for the response to the POST request (before the page redirects)
        //    var response = await responseTask;

        //    // Check if the response status is 200 (success)
        //    Assert.That(response.Status, Is.EqualTo(200), "Expected status code 200");

        //    // Log the response for debugging
        //    var json = await response.TextAsync();
        //    TestContext.Out.WriteLine($"Employee added: {empName} | Response: {json}");

        //    // Optionally, wait for navigation to the home page (after the redirect)
        //    await _page.WaitForNavigationAsync(new PageWaitForNavigationOptions { WaitUntil = WaitUntilState.NetworkIdle });
        //}


        [Test]
        [TestCaseSource(nameof(EmployeeData))]
        [Obsolete]
        public async Task InsertEmployeeTest(string empNo, string empName, string empBday, string empGender, string empContact)
        {
            // Navigate to the employee form
            await _page.GotoAsync("http://localhost:3000/employee/new", new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            });

            // Wait for the form fields to be visible (important for React apps)
            await _page.WaitForSelectorAsync("[name='empNo']", new()
            {
                State = WaitForSelectorState.Visible
            });

            // Use Locators for form fields (more stable than direct FillAsync)
            var empNoInput = _page.Locator("[name='empNo']");
            var empNameInput = _page.Locator("[name='empName']");
            var empBdayInput = _page.Locator("[name='empBday']");
            var empGenderInput = _page.Locator("[name='empGender']");
            var empContactInput = _page.Locator("[name='empContact']");

            // Fill the form with test data
            await empNoInput.FillAsync(empNo);
            await empNameInput.FillAsync(empName);
            await empBdayInput.FillAsync(empBday);
            await empGenderInput.FillAsync(empGender);
            await empContactInput.FillAsync(empContact);

            // Wait for network idle to ensure no background requests are in progress
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Capture the response for the POST request before clicking the submit button
            var responseTask = _page.WaitForResponseAsync(
                r => r.Url.Contains("/employee") && r.Request.Method == "POST",
                new PageWaitForResponseOptions { Timeout = 30000 } // Wait up to 10 seconds
            );

            // Click the submit button (this triggers the POST request)
            await _page.Locator("button[type='submit']").ClickAsync();

            // Wait for the response from the POST request (before the page redirects)
            var response = await responseTask;

            // Assert that the response status is 200 (success)
            Assert.That(response.Status, Is.EqualTo(200), "Expected status code 200");

            // Log the response for debugging purposes
            var json = await response.TextAsync();
            TestContext.Out.WriteLine($"Employee added: {empName} | Response: {json}");

            // Wait for navigation to complete (this happens after the redirect to the home page)
            await _page.WaitForNavigationAsync(new PageWaitForNavigationOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle
            });

            // Optional: You can perform additional assertions to check if the employee was successfully added
            // For example, checking if the employee name appears in the list of employees
        }
    }
}