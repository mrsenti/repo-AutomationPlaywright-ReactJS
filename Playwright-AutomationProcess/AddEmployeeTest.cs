using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

public class AddEmployeeTest : IAsyncLifetime
{
    private readonly IPlaywright _playwright;
    private readonly IBrowser _browser;

    public AddEmployeeTest()
    {
        _playwright = Playwright.CreateAsync().Result;
        _browser = _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }).Result;
    }

    [Fact]
    public async Task AddEmployeeFromExcelTest()
    {
        var page = await _browser.NewPageAsync();

        // Read employee data from Excel
        var employeeData = ExcelHelper.ReadExcelFile("TestData/Employees.xlsx"); // Path to your Excel file

        foreach (var employee in employeeData)
        {
            // Navigate to the "Add Employee" form page
            await page.GotoAsync("http://localhost:3000/employee");  // Replace with your actual URL

            // Fill in the form fields using the data from Excel
            //await page.FillAsync("input[name='empNo']", employee["empNo"]);
            //await page.FillAsync("input[name='empName']", employee["empName"]);
            //await page.FillAsync("input[name='empBday']", employee["empBday"]);
            //await page.FillAsync("input[name='empGender']", employee["empGender"]);
            //await page.FillAsync("input[name='empContact']", employee["empContact"]);

            await page.FillAsync("input[name='empNo']", employee.EmpNo);
            await page.FillAsync("input[name='empName']", employee.EmpName);
            await page.FillAsync("input[name='empBday']", employee.EmpBday);
            await page.FillAsync("input[name='empGender']", employee.EmpGender);
            await page.FillAsync("input[name='empContact']", employee.EmpContact);


            // Click the "Add New" button
            await page.ClickAsync("button[type='submit']");

            // Optionally, wait for the page to reload or check if the employee is listed
            await page.WaitForSelectorAsync("text=Employee Added"); // Adjust selector for confirmation message or result
        }

        // Cleanup
        await page.CloseAsync();
    }

    // Close the browser after tests are done
    public async Task DisposeAsync()
    {
        await _browser.CloseAsync();
        _playwright.Dispose();
    }

    public Task InitializeAsync() => Task.CompletedTask;
}