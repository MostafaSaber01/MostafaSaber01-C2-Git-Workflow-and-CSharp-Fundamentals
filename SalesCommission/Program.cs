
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

// Target Achievement
decimal targetAchievement = 0m;
string performanceStatus = "";

// Commission Calculation
decimal commissionRate = 0m;
decimal originalCommission = 0m;
decimal returnRate = 0m;
decimal commissionDeduction = 0m;
decimal finalCommission = 0m;
decimal performanceBonus = 0m;
decimal finalMonthlyCompensation = 0m;

if (isValid)
{
    targetAchievement = netSales / monthlyTarget * 100m;

    if (targetAchievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100m)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement < 150m)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    originalCommission = netSales * commissionRate;
    if (grossMonthlySales == 0m)
    {
        returnRate = 0m;
    }
    else
    {
        returnRate = returnedProductsValue / grossMonthlySales * 100m;
    }

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.50m;
    }
    else
    {
        commissionDeduction = 0m;
    }

    finalCommission = originalCommission - commissionDeduction;

    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }

    finalMonthlyCompensation = basicMonthlySalary + finalCommission + performanceBonus;
}

// Output
if (isValid)
{
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("Employee Name: " + employeeName);
    Console.WriteLine("Basic Monthly Salary: " + basicMonthlySalary + " EGP");
    Console.WriteLine("Gross Sales: " + grossMonthlySales + " EGP");
    Console.WriteLine("Returned Products: " + returnedProductsValue + " EGP");
    Console.WriteLine("Net Sales: " + netSales + " EGP");
    Console.WriteLine("Monthly Target: " + monthlyTarget + " EGP");
    Console.WriteLine("Target Achievement: " + targetAchievement + "%");
    Console.WriteLine("Performance Status: " + performanceStatus);
    Console.WriteLine("Return Rate: " + returnRate + "%");
    Console.WriteLine("Commission Rate: " + (commissionRate * 100m) + "%");
    Console.WriteLine("Original Commission: " + originalCommission + " EGP");
    Console.WriteLine("Commission Deduction: " + commissionDeduction + " EGP");
    Console.WriteLine("Final Commission: " + finalCommission + " EGP");
    Console.WriteLine("Performance Bonus: " + performanceBonus + " EGP");
    Console.WriteLine("Final Monthly Compensation: " + finalMonthlyCompensation + " EGP");
}
else
{
    Console.WriteLine(errorMessage);
}
