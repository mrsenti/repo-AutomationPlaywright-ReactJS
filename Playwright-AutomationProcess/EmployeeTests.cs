using NUnit.Framework;
using Microsoft.Playwright;
using System.Threading.Tasks;

[TestFixture]
public class EmployeeTests
{
    [Test]
    public async Task AddEmployeesFromExcel()
    {
        //var employees = ExcelHelper.ReadExcelFile("TestData/Employees.xlsx");

        //using var playwright = await Playwright.CreateAsync();
        //await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        //{
        //    Headless = false // show browser interaction
        //});

        //var context = await browser.NewContextAsync();
        //var page = await context.NewPageAsync();

        //// Debug: log all requests and responses (optional)
        //page.Request += (_, request) =>
        //{
        //    Console.WriteLine($"REQUEST: {request.Method} {request.Url}");
        //};
        //page.Response += (_, response) =>
        //{
        //    Console.WriteLine($"RESPONSE: {response.Status} {response.Url}");
        //};

        //foreach (var emp in employees)
        //{
        //    await page.GotoAsync("http://localhost:3000/employee/new"); //http://localhost:5000/api/employee

        //    //await page.GotoAsync("https://localhost:5237/api/employee");

        //    await page.FillAsync("input[name='empNo']", emp.EmpNo);
        //    await page.FillAsync("input[name='empName']", emp.EmpName);
        //    await page.FillAsync("input[name='empBday']", emp.EmpBday);
        //    await page.FillAsync("input[name='empGender']", emp.EmpGender);
        //    await page.FillAsync("input[name='empContact']", emp.EmpContact);

        //    //await page.ClickAsync("button[type='submit']");

        //    //await page.WaitForURLAsync("http://localhost:3000/employee/new");

        //    //var response = await page.WaitForResponseAsync("https://localhost:7207/api/employee");

        //    //var response = await page.WaitForResponseAsync(resp =>
        //    //    resp.Url.Contains("/employee/new") &&
        //    //    resp.Request.Method == "POST"
        //    //);

        //    //var response = await page.WaitForResponseAsync(resp =>
        //    //    resp.Url.Contains("/employee") &&
        //    //    resp.Request.Method == "POST"
        //    //);

        //    //await page.ClickAsync("button[type='submit']");

        //    //Console.WriteLine($"URL: {response.Url}");
        //    //Console.WriteLine($"Status: {response.Status}");

        //    //var waitForResponse = page.WaitForResponseAsync(resp =>
        //    //    resp.Url.Contains("/api/employee") &&
        //    //    resp.Request.Method == "POST"
        //    //);

        //    //await page.ClickAsync("button[type='submit']");

        //    //var response = await waitForResponse;

        //    //Console.WriteLine($"Status: {response.Status}");

        //    //// Wait for the POST request response BEFORE clicking
        //    //var waitForResponse = page.WaitForResponseAsync(resp =>
        //    //    resp.Url.Contains("/api/employee") && resp.Request.Method == "POST"
        //    //);

        //    //// Click submit
        //    //await page.ClickAsync("button[type='submit']");

        //    //// Await the backend response
        //    //var response = await waitForResponse;

        //    //var waitForResponse = page.WaitForResponseAsync(resp => resp.Url.Contains("http://localhost:5237/api/employee") && resp.Request.Method == "POST");

        //    //await page.ClickAsync("button[type='submit']");

        //    //var response = await waitForResponse;

        //    //Console.WriteLine($"Status: {response.Status}");
        //    //Console.WriteLine($"Request URL: {response.Url}");

        //    // Wait for POST request
        //    var waitForResponse = page.WaitForResponseAsync(resp =>
        //        resp.Request.Method == "POST" &&
        //        resp.Url.EndsWith("/api/employee") // or exact URL you got from logging
        //    );

        //    await page.ClickAsync("button[type='submit']");

        //    var response = await waitForResponse;

        //    if (response.Status == 200 || response.Status == 201)
        //    {
        //        Console.WriteLine($"✅ Employee {emp.EmpNo} submitted successfully.");
        //    }
        //    else
        //    {
        //        Console.WriteLine($"❌ Employee {emp.EmpNo} failed. Status: {response.Status}");
        //    }

        //    // Log result
        //    Console.WriteLine($"=====================================================================================================");
        //    Console.WriteLine($"Response: {response.Url} - Method: {response.Request.Method}");
        //    Console.WriteLine($"Response: {response.Url} - Emp No: {emp.EmpNo}");
        //    Console.WriteLine($"Response: {response.Url} - Emp Name: {emp.EmpName}");
        //    Console.WriteLine($"Response: {response.Url} - Emp Bday: {emp.EmpBday}");
        //    Console.WriteLine($"Response: {response.Url} - Emp Gender: {emp.EmpGender}");
        //    Console.WriteLine($"Response: {response.Url} - Emp Contact: {emp.EmpContact}");
        //    Console.WriteLine($"Response: {response.Url} - Status {response.Status}");
        //    Console.WriteLine($"=====================================================================================================\n\n");

        //page.Response += async (_, response) =>
        //{
        //    if (response.Url.Contains("/employee/new") && response.Status == 200)
        //    {
        //        Console.WriteLine($"=====================================================================================================");
        //        Console.WriteLine($"Response: {response.Url} - Method: {response.Request.Method}");
        //        Console.WriteLine($"Response: {response.Url} - Emp No: {emp.EmpNo}");
        //        Console.WriteLine($"Response: {response.Url} - Emp Name: {emp.EmpName}");
        //        Console.WriteLine($"Response: {response.Url} - Emp Bday: {emp.EmpBday}");
        //        Console.WriteLine($"Response: {response.Url} - Emp Gender: {emp.EmpGender}");
        //        Console.WriteLine($"Response: {response.Url} - Emp Contact: {emp.EmpContact}");
        //        Console.WriteLine($"Response: {response.Url} - Status {response.Status}");
        //        Console.WriteLine($"=====================================================================================================\n\n");
        //        //var body = await response.TextAsync();
        //        //Console.WriteLine($"Employee/New Response Body: {body}");
        //    }
        //};

        var employees = ExcelHelper.ReadExcelFile("TestData/Employees.xlsx");

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false, // show browser interaction
        });

        var contextOptions = new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true  // Ignore SSL certificate validation for self-signed certificates
        };

        var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();

        // Optional: log all requests and responses for debugging
        page.Request += (_, request) =>
        {
            Console.WriteLine($"REQUEST: {request.Method} {request.Url}");
        };
        page.Response += (_, response) =>
        {
            Console.WriteLine($"RESPONSE: {response.Status} {response.Url}");
        };

        foreach (var emp in employees)
        {
            // Navigate to the employee creation form
            await page.GotoAsync("http://localhost:3000/employee/new");

            // Fill the form fields
            await page.FillAsync("input[name='empNo']", emp.EmpNo);
            await page.FillAsync("input[name='empName']", emp.EmpName);
            await page.FillAsync("input[name='empBday']", emp.EmpBday);
            await page.FillAsync("input[name='empGender']", emp.EmpGender);
            await page.FillAsync("input[name='empContact']", emp.EmpContact);

            //// Wait for POST request to the backend API
            //var waitForResponse = page.WaitForResponseAsync(resp =>
            //    resp.Request.Method == "POST" && resp.Url.Contains("https://localhost:7207/api/employee"),
            //     60000   // 60 seconds
            //);

            // Wait for the POST request to the backend API
            var waitForResponse = page.WaitForResponseAsync(
                resp => resp.Request.Method == "POST" && resp.Url.Contains("https://localhost:7207/api/employee"),
                new PageWaitForResponseOptions { Timeout = 120000 }
            );

            // Click the submit button
            await page.ClickAsync("button[type='submit']");

            // Capture the backend response
            var response = await waitForResponse;

            // Log the result
            if (response.Status == 200 || response.Status == 201)
            {
                Console.WriteLine($"✅ Employee {emp.EmpNo} submitted successfully. Status: {response.Status}");
            }
            else
            {
                Console.WriteLine($"❌ Employee {emp.EmpNo} failed. Status: {response.Status}");
            }

            Console.WriteLine("=====================================================================================================");
            Console.WriteLine($"Response URL: {response.Url}");
            Console.WriteLine($"Request Method: {response.Request.Method}");
            Console.WriteLine($"Emp No: {emp.EmpNo}");
            Console.WriteLine($"Emp Name: {emp.EmpName}");
            Console.WriteLine($"Emp Bday: {emp.EmpBday}");
            Console.WriteLine($"Emp Gender: {emp.EmpGender}");
            Console.WriteLine($"Emp Contact: {emp.EmpContact}");
            Console.WriteLine($"Response Status: {response.Status}");
            Console.WriteLine("=====================================================================================================\n\n");
        }
    }
}
