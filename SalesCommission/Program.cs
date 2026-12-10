// Employee and Sales Data
string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000m;
decimal grossMonthlySales = 210000m;
decimal returnedProductsValue = 6000m;
decimal monthlyTarget = 120000m;

// Validation
bool isValid = grossMonthlySales >= returnedProductsValue;
string errorMessage = "";

// Net Sales Calculation
decimal netSales = 0m;

if (isValid)
{
    netSales = grossMonthlySales - returnedProductsValue;
}
else
{
    errorMessage = "Returned products value cannot exceed gross monthly sales.";
}

// Target Achievement
decimal targetAchievement = netSales / monthlyTarget * 100m;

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
