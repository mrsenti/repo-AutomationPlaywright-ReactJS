using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using ClosedXML.Excel;

namespace PlaywrightTests
{
    public class EmployeeFormTests
    {
        private IBrowser _browser;
        private IPage _page;
        private IPlaywright _playwright;
        private IBrowserContext _context;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false, // show browser
                SlowMo = 500      // slow down for visibility
            });
            _context = await _browser.NewContextAsync();
            _page = await _context.NewPageAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        //[Test]
        //public async Task AddEmployeesFromExcel()
        //{
        //    // Navigate to your React app form
        //    await _page.GotoAsync("http://localhost:3000/employee/new");

        //    // Load Excel data
        //    using var workbook = new XLWorkbook("TestData/Employees.xlsx");
        //    var worksheet = workbook.Worksheet(1);

        //    foreach (var row in worksheet.RowsUsed().Skip(1)) // skip header
        //    {
        //        string empNo = row.Cell(1).GetString();
        //        string empName = row.Cell(2).GetString();
        //        string empBday = row.Cell(3).GetDateTime().ToString("MM/dd/yyyy"); ;
        //        string empGender = row.Cell(4).GetString();
        //        string empContact = row.Cell(5).GetString();

        //        // Fill form fields
        //        await _page.FillAsync("input[name='empNo']", empNo);
        //        await _page.FillAsync("input[name='empName']", empName);
        //        await _page.FillAsync("input[name='empBday']", empBday);
        //        await _page.FillAsync("input[name='empGender']", empGender);
        //        await _page.FillAsync("input[name='empContact']", empContact);

        //        //// Submit form
        //        //await _page.ClickAsync("button[type='submit']");

        //        //// Wait for confirmation or navigation
        //        //await _page.WaitForTimeoutAsync(2000);

        //        //// Navigate back to form for next entry
        //        //await _page.GotoAsync("http://localhost:3000/employee/new");

        //        //// Submit form and wait for POST request
        //        //var response = await _page.RunAndWaitForResponseAsync( 
        //        //    async () => await _page.ClickAsync("button[type='submit']"), 
        //        //    r => r.Request.Method == "POST" && r.Url.Contains("/employee") ); 

        //        //// Assert backend responded successfully
        //        //Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(201), $"Employee {empNo} not inserted, got status {response.Status}");

        //        // Click submit
        //        await _page.ClickAsync("button[type='submit']"); 

        //        // Wait for any network activity
        //        var responses = await _page.WaitForResponseAsync(r => r.Request.Method == "POST"); 
        //        Console.WriteLine($"Got response {responses.Url} with status {responses.Status}"); 

        //        Assert.That(responses.Status, Is.EqualTo(200).Or.EqualTo(201));

        //        // Optional: wait for success message or redirect
        //        await _page.WaitForTimeoutAsync(1000);
        //    }
        //}

        [Test, Order(1)]
        public async Task AddEmployeesFromExcel()
        {
            using var workbook = new XLWorkbook("TestData/Employees.xlsx");
            var worksheet = workbook.Worksheet(1);

            //foreach (var row in worksheet.RowsUsed().Skip(1))
            //{
            //    string empNo = row.Cell(1).GetString();
            //    string empName = row.Cell(2).GetString();
            //    string empBday = row.Cell(3).GetDateTime().ToString("MM/dd/yyyy"); // clean date
            //    string empGender = row.Cell(4).GetString();
            //    string empContact = row.Cell(5).GetString();

            //    await _page.GotoAsync("http://localhost:3000/employee/new");
            //    await _page.WaitForSelectorAsync("form.add-form");

            //    await _page.FillAsync("input[name='empNo']", empNo);
            //    await _page.FillAsync("input[name='empName']", empName);
            //    await _page.FillAsync("input[name='empBday']", empBday);
            //    await _page.FillAsync("input[name='empGender']", empGender);
            //    await _page.FillAsync("input[name='empContact']", empContact);

            //    // Submit and wait for backend response
            //    var response = await _page.RunAndWaitForResponseAsync(
            //        async () => await _page.ClickAsync("button[type='submit']"),
            //        r => r.Request.Method == "POST" && r.Url.Contains("/employee/new")
            //    );

            //    Console.WriteLine($"Got response {response.Url} with status {response.Status}");
            //    Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(201),
            //        $"Employee {empNo} not inserted, got status {response.Status}");

            //    await _page.WaitForTimeoutAsync(1000);
            //}

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                string empNo = row.Cell(1).GetString();
                string empName = row.Cell(2).GetString();
                string empBday = row.Cell(3).GetDateTime().ToString("MM/dd/yyyy");
                string empGender = row.Cell(4).GetString();
                string empContact = row.Cell(5).GetString();

                // Navigate to form for this employee
                await _page.GotoAsync("http://localhost:3000/employee/new");
                await _page.WaitForSelectorAsync("form.add-form");

                // Fill fields
                await _page.FillAsync("input[name='empNo']", empNo);
                await _page.FillAsync("input[name='empName']", empName);
                await _page.FillAsync("input[name='empBday']", empBday);
                await _page.FillAsync("input[name='empGender']", empGender);
                await _page.FillAsync("input[name='empContact']", empContact);

                // Submit and wait for backend response
                var response = await _page.RunAndWaitForResponseAsync(
                    async () => await _page.ClickAsync("button[type='submit']"),
                    r => r.Request.Method == "POST" && r.Url.Contains("/employee")
                );

                Console.WriteLine($"Got response {response.Url} with status {response.Status}");
                Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(201));

                // 🔑 Reset before next row
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await _page.GotoAsync("http://localhost:3000/employee/new");
                await _page.WaitForSelectorAsync("form.add-form");
            }

        }

        [Test, Order(2)]
        public async Task EditEmployeesFromExcel()
        {
            using var workbook = new XLWorkbook("TestData/EditEmployees.xlsx");
            var worksheet = workbook.Worksheet(1);

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                string empNo = row.Cell(1).GetString();
                string empName = row.Cell(2).GetString();
                string empBday = row.Cell(3).GetDateTime().ToString("MM/dd/yyyy");
                string empGender = row.Cell(4).GetString();
                string empContact = row.Cell(5).GetString();

                // Navigate to form for this employee
                await _page.GotoAsync($"http://localhost:3000/employee/edit/{empNo}");
                //// Wait until the form is visible
                //await _page.Locator("form.edit-form").WaitForAsync(new() { State = WaitForSelectorState.Visible });
                await _page.WaitForSelectorAsync("form.edit-form");


                // Fill fields
                await _page.FillAsync("input[name='empNo']", empNo);
                await _page.FillAsync("input[name='empName']", empName);
                await _page.FillAsync("input[name='empBday']", empBday);
                await _page.FillAsync("input[name='empGender']", empGender);
                await _page.FillAsync("input[name='empContact']", empContact);

                // Submit and wait for backend response
                var response = await _page.RunAndWaitForResponseAsync(
                    async () => await _page.ClickAsync("button[type='submit']"),
                    r => r.Request.Method == "PUT" && r.Url.Contains("/employee")
                );

                Console.WriteLine($"Got response {response.Url} with status {response.Status}");
                Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(201));

                // 🔑 Reset before next row
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await _page.GotoAsync($"http://localhost:3000/employee/edit/{empNo}");
                await _page.WaitForSelectorAsync("form.edit-form");
            }

        }

        [Test, Order(3)]
        public async Task DeleteEmployeesFromExcel()
        {
            using var workbook = new XLWorkbook("TestData/EditEmployees.xlsx");
            var worksheet = workbook.Worksheet(1);

            // Attach dialog handler once
            _page.Dialog += async (_, dialog) =>
            {
                if (dialog.Type == DialogType.Confirm)
                {
                    await dialog.AcceptAsync();
                }
            };

            // Navigate to employee list once
            await _page.GotoAsync("http://localhost:3000");

            //foreach (var row in worksheet.RowsUsed().Skip(1))
            //{
            //    string empNo = row.Cell(1).GetString();

            //    // Click delete and wait for DELETE response
            //    var response = await _page.RunAndWaitForResponseAsync(
            //        async () => await _page.ClickAsync($"button.btn.btn-danger.btn-sm[data-id='{empNo}']"),
            //        r => r.Request.Method == "DELETE" && r.Url.EndsWith($"/employee/{empNo}")
            //    );

            //    Console.WriteLine($"Got response {response.Url} with status {response.Status}");
            //    Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(404));

            //    // Wait for table update after deletion
            //    await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            //}

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                string empNo = row.Cell(1).GetString();

                // Click delete and wait for DELETE response
                var response = await _page.RunAndWaitForResponseAsync(
                    async () => await _page.ClickAsync($"button.btn.btn-danger.btn-sm[data-id='{empNo}']"),
                    r => r.Request.Method == "DELETE" && r.Url.EndsWith($"/employee/{empNo}")
                );

                Console.WriteLine($"Got response {response.Url} with status {response.Status}");
                Assert.That(response.Status, Is.EqualTo(200).Or.EqualTo(404));

                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }

        }
    }
}
