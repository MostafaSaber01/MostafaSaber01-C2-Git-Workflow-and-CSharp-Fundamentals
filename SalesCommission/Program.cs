
// Employee and Sales Data
string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000m;
decimal grossMonthlySales = 210000m;
decimal returnedProductsValue = 6000m;
decimal monthlyTarget = 120000m;

// Validation
bool isValid = true;
string errorMessage = "";

// Net Sales Calculation
decimal netSales = 0m;

if (basicMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossMonthlySales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProductsValue > grossMonthlySales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}
else
{
    netSales = grossMonthlySales - returnedProductsValue;
}

// Output
if (isValid)
{
    Console.WriteLine("Employee Name: " + employeeName);
    Console.WriteLine("Net Sales: " + netSales + " EGP");
}
else
{
    Console.WriteLine(errorMessage);
}
