
using System;
using System.Globalization;

namespace SmartLoanManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // STORY 2.1 - CUSTOMER INFORMATION
            // ==========================================

            // 1. READ CUSTOMER INFORMATION

            Console.Write("Application Date (DD/MM/YYYY): ");
            DateOnly applicationDate = DateOnly.ParseExact(
                Console.ReadLine()!,
                "dd/MM/yyyy"
            );

            Console.Write("Full Name: ");
            string fullName = Console.ReadLine()!;

            Console.Write("National ID: ");
            string nationalId = Console.ReadLine()!;

            Console.Write("Email: ");
            string email = Console.ReadLine()!;

            Console.Write("Date of Birth (DD/MM/YYYY): ");
            DateOnly dateOfBirth = DateOnly.ParseExact(
                Console.ReadLine()!,
                "dd/MM/yyyy"
            );

            Console.Write("Employment Start Date (DD/MM/YYYY): ");
            DateOnly employmentStartDate = DateOnly.ParseExact(
                Console.ReadLine()!,
                "dd/MM/yyyy"
            );

            Console.Write("Monthly Net Income: ");
            decimal monthlyNetIncome = decimal.Parse(
                Console.ReadLine()!
            );

            Console.Write("Monthly Living Expenses: ");
            decimal monthlyLivingExpenses = decimal.Parse(
                Console.ReadLine()!
            );

            Console.Write("Existing Monthly Debt Payments: ");
            decimal existingMonthlyDebtPayments = decimal.Parse(
                Console.ReadLine()!
            );

            Console.Write("Requested Financing Amount: ");
            decimal requestedAmount = decimal.Parse(
                Console.ReadLine()!
            );

            Console.Write("Financing Duration (Months): ");
            int durationInMonths = int.Parse(
                Console.ReadLine()!
            );

            Console.Write("Annual Interest Rate (%): ");
            decimal annualInterestRate = decimal.Parse(
                Console.ReadLine()!
            );


            // ==========================================
            // 2. VALIDATE CUSTOMER INFORMATION
            // ==========================================

            bool isNationalIdValid = nationalId.Length == 14;

            for (int i = 0; i < nationalId.Length; i++)
            {
                if (!char.IsDigit(nationalId[i]))
                {
                    isNationalIdValid = false;
                    break;
                }
            }

            if (!isNationalIdValid)
            {
                Console.WriteLine(
                    "Error: National identification number must contain exactly 14 digits."
                );
                return;
            }

            if (dateOfBirth > applicationDate)
            {
                Console.WriteLine(
                    "Error: Date of birth cannot be in the future."
                );
                return;
            }

            if (employmentStartDate > applicationDate)
            {
                Console.WriteLine(
                    "Error: Employment start date cannot be in the future."
                );
                return;
            }

            if (employmentStartDate < dateOfBirth)
            {
                Console.WriteLine(
                    "Error: Employment start date cannot be earlier than the date of birth."
                );
                return;
            }

            if (monthlyNetIncome <= 0)
            {
                Console.WriteLine(
                    "Error: Monthly net income must be greater than zero."
                );
                return;
            }

            if (monthlyLivingExpenses < 0)
            {
                Console.WriteLine(
                    "Error: Monthly living expenses cannot be negative."
                );
                return;
            }

            if (existingMonthlyDebtPayments < 0)
            {
                Console.WriteLine(
                    "Error: Existing monthly debt payments cannot be negative."
                );
                return;
            }

            if (requestedAmount <= 0)
            {
                Console.WriteLine(
                    "Error: Requested financing amount must be greater than zero."
                );
                return;
            }

            if (durationInMonths <= 0)
            {
                Console.WriteLine(
                    "Error: Financing duration must be greater than zero."
                );
                return;
            }

            if (annualInterestRate < 0)
            {
                Console.WriteLine(
                    "Error: Annual interest rate cannot be negative."
                );
                return;
            }


            // ==========================================
            // 3. FORMAT CUSTOMER INFORMATION
            // ==========================================

            TextInfo textInfo =
                CultureInfo.InvariantCulture.TextInfo;

            fullName = textInfo.ToTitleCase(
                fullName.Trim().ToLowerInvariant()
            );

            email = email.Trim().ToLowerInvariant();

            int atIndex = email.LastIndexOf('@');

            string emailProvider =
                email.Substring(atIndex + 1);

            string maskedNationalId =
                "**********" + nationalId.Substring(10, 4);

            string customerReference =
                "LN-" +
                applicationDate.ToString("yyyyMMdd") +
                "-" +
                nationalId.Substring(10, 4);


            // ==========================================
            // 4. CALCULATE AGE
            // ==========================================

            int age =
                applicationDate.Year - dateOfBirth.Year;

            if (applicationDate.Month < dateOfBirth.Month ||
                (applicationDate.Month == dateOfBirth.Month &&
                 applicationDate.Day < dateOfBirth.Day))
            {
                age--;
            }


            // ==========================================
            // 5. CALCULATE EMPLOYMENT DURATION
            // ==========================================

            int employmentDuration =
                (applicationDate.Year - employmentStartDate.Year) * 12 +
                applicationDate.Month - employmentStartDate.Month;

            if (applicationDate.Day < employmentStartDate.Day)
            {
                employmentDuration--;
            }


            // ==========================================
            // STORY 2.3 - FINANCING PLANS
            // ==========================================

            // ==========================================
            // 6. CALCULATE REDUCING BALANCE INSTALLMENT
            // ==========================================

            decimal monthlyInterestRate =
                annualInterestRate / 12m / 100m;

            decimal reducingInstallment;

            if (monthlyInterestRate == 0)
            {
                reducingInstallment =
                    requestedAmount / durationInMonths;
            }
            else
            {
                decimal compoundFactor = 1m;

                for (int i = 0; i < durationInMonths; i++)
                {
                    compoundFactor *=
                        (1m + monthlyInterestRate);
                }

                reducingInstallment =
                    requestedAmount *
                    monthlyInterestRate *
                    compoundFactor /
                    (compoundFactor - 1m);
            }

            reducingInstallment = Math.Round(
                reducingInstallment,
                2,
                MidpointRounding.AwayFromZero
            );


            // ==========================================
            // 7. CALCULATE FLAT INTEREST PLAN
            // ==========================================

            decimal flatTotalInterest =
                requestedAmount *
                (annualInterestRate / 100m) *
                durationInMonths / 12m;

            flatTotalInterest = Math.Round(
                flatTotalInterest,
                2,
                MidpointRounding.AwayFromZero
            );

            decimal flatInstallment =
                (requestedAmount + flatTotalInterest) /
                durationInMonths;

            flatInstallment = Math.Round(
                flatInstallment,
                2,
                MidpointRounding.AwayFromZero
            );

            decimal flatTotalRepayment =
                requestedAmount + flatTotalInterest;


            // ==========================================
            // 8. CALCULATE REDUCING BALANCE TOTAL INTEREST
            // ==========================================

            decimal reducingOpeningBalance = requestedAmount;

            decimal reducingTotalInterest = 0m;

            for (int month = 1;
                 month <= durationInMonths;
                 month++)
            {
                decimal monthlyInterest = Math.Round(
                    reducingOpeningBalance * monthlyInterestRate,
                    2,
                    MidpointRounding.AwayFromZero
                );

                decimal monthlyPayment;

                if (month == durationInMonths)
                {
                    monthlyPayment =
                        reducingOpeningBalance + monthlyInterest;
                }
                else
                {
                    monthlyPayment = reducingInstallment;
                }

                decimal principal =
                    monthlyPayment - monthlyInterest;

                decimal closingBalance = Math.Round(
                    reducingOpeningBalance - principal,
                    2,
                    MidpointRounding.AwayFromZero
                );

                reducingTotalInterest += monthlyInterest;

                reducingOpeningBalance = closingBalance;
            }

            decimal reducingTotalRepayment =
                requestedAmount + reducingTotalInterest;


            // ==========================================
            // 9. CALCULATE DIFFERENCES
            // ==========================================

            decimal installmentDifference = Math.Abs(
                flatInstallment - reducingInstallment
            );

            decimal interestDifference = Math.Abs(
                flatTotalInterest - reducingTotalInterest
            );

            decimal repaymentDifference = Math.Abs(
                flatTotalRepayment - reducingTotalRepayment
            );


            // ==========================================
            // 10. IDENTIFY LOWER COST PLAN
            // ==========================================

            string lowerCostPlan;

            if (flatTotalRepayment < reducingTotalRepayment)
            {
                lowerCostPlan = "Flat Interest";
            }
            else if (reducingTotalRepayment < flatTotalRepayment)
            {
                lowerCostPlan = "Reducing Balance";
            }
            else
            {
                lowerCostPlan = "Both plans cost the same";
            }


            // ==========================================
            // STORY 2.2 - FINANCIAL ASSESSMENT
            // ==========================================

            // ==========================================
            // 11. CALCULATE FINANCIAL ASSESSMENT
            // ==========================================

            decimal disposableIncomeBeforeFinancing =
                monthlyNetIncome -
                monthlyLivingExpenses -
                existingMonthlyDebtPayments;

            decimal currentDtiRatio =
                existingMonthlyDebtPayments /
                monthlyNetIncome * 100m;

            decimal totalMonthlyDebtAfterFinancing =
                existingMonthlyDebtPayments +
                reducingInstallment;

            decimal updatedDtiRatio =
                totalMonthlyDebtAfterFinancing /
                monthlyNetIncome * 100m;

            decimal remainingMonthlyIncome =
                monthlyNetIncome -
                monthlyLivingExpenses -
                totalMonthlyDebtAfterFinancing;


            // ==========================================
            // STORY 2.4 - ELIGIBILITY AND RISK
            // ==========================================

            // ==========================================
            // 12. CHECK CUSTOMER ELIGIBILITY
            // ==========================================

            bool isApproved = true;

            string rejectionReasons = "";

            if (age < 21 || age > 60)
            {
                isApproved = false;

                rejectionReasons +=
                    "Customer age must be between 21 and 60 years.\n";
            }

            if (monthlyNetIncome < 5000m)
            {
                isApproved = false;

                rejectionReasons +=
                    "Monthly net income must be at least 5,000.00 EGP.\n";
            }

            if (employmentDuration < 6)
            {
                isApproved = false;

                rejectionReasons +=
                    "Employment duration must be at least 6 completed months.\n";
            }

            if (durationInMonths < 6 || durationInMonths > 60)
            {
                isApproved = false;

                rejectionReasons +=
                    "Financing duration must be between 6 and 60 months.\n";
            }

            if (requestedAmount > 500000m)
            {
                isApproved = false;

                rejectionReasons +=
                    "Requested financing amount must not exceed 500,000.00 EGP.\n";
            }

            if (updatedDtiRatio > 40m)
            {
                isApproved = false;

                rejectionReasons +=
                    "Updated debt-to-income ratio must not exceed 40.00%.\n";
            }

            if (remainingMonthlyIncome < 2000m)
            {
                isApproved = false;

                rejectionReasons +=
                    "Remaining monthly income must be at least 2,000.00 EGP.\n";
            }


            // ==========================================
            // 13. DETERMINE CUSTOMER RISK LEVEL
            // ==========================================

            string riskLevel;

            if (updatedDtiRatio <= 20m)
            {
                riskLevel = "Low Risk";
            }
            else if (updatedDtiRatio <= 30m)
            {
                riskLevel = "Medium Risk";
            }
            else if (updatedDtiRatio <= 40m)
            {
                riskLevel = "High Risk";
            }
            else
            {
                riskLevel = "Unacceptable Risk";
            }


            // ==========================================
            // STORY 2.5 - REPAYMENT SCHEDULE
            // ==========================================

            // ==========================================
            // 14. CALCULATE PAYMENT DATES
            // ==========================================

            DateOnly firstPaymentDate =
                applicationDate.AddMonths(1);

            DateOnly finalPaymentDate =
                applicationDate.AddMonths(durationInMonths);


            // ==========================================
            // STORY 2.6 - FINAL FINANCING REPORT
            // ==========================================

            // ==========================================
            // 15. DISPLAY FINAL REPORT HEADER
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("==============================================================================================");
            Console.WriteLine("                    SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
            Console.WriteLine("==============================================================================================");

            Console.WriteLine(
                $"Customer Reference                    : {customerReference}");

            Console.WriteLine(
                $"Application Date                      : {applicationDate:dd/MM/yyyy}");

            Console.WriteLine("----------------------------------------------------------------------------------------------");


            // ==========================================
            // 16. CUSTOMER PROFILE
            // ==========================================

            Console.WriteLine("CUSTOMER PROFILE");

            Console.WriteLine(
                $"Full Name                             : {fullName}");

            Console.WriteLine(
                $"National ID                            : {maskedNationalId}");

            Console.WriteLine(
                $"Email                                  : {email}");

            Console.WriteLine(
                $"Email Provider                        : {emailProvider}");

            Console.WriteLine(
                $"Date of Birth                         : {dateOfBirth:dd/MM/yyyy}");

            Console.WriteLine(
                $"Age                                   : {age} years");

            Console.WriteLine(
                $"Employment Start Date                 : {employmentStartDate:dd/MM/yyyy}");

            Console.WriteLine(
                $"Employment Duration                   : {employmentDuration} months");

            Console.WriteLine("----------------------------------------------------------------------------------------------");


            // ==========================================
            // 17. REQUESTED FINANCING
            // ==========================================

            Console.WriteLine("REQUESTED FINANCING");

            Console.WriteLine(
                $"Financing Amount                      : {requestedAmount:N2} EGP");

            Console.WriteLine(
                $"Financing Duration                    : {durationInMonths} months");

            Console.WriteLine(
                $"Annual Interest Rate                  : {annualInterestRate:N2}%");

            Console.WriteLine("----------------------------------------------------------------------------------------------");


            // ==========================================
            // 18. FINANCIAL POSITION
            // ==========================================

            Console.WriteLine("FINANCIAL POSITION");

            Console.WriteLine(
                $"Monthly Net Income                    : {monthlyNetIncome:N2} EGP");

            Console.WriteLine(
                $"Monthly Living Expenses               : {monthlyLivingExpenses:N2} EGP");

            Console.WriteLine(
                $"Existing Monthly Debt Payments        : {existingMonthlyDebtPayments:N2} EGP");

            Console.WriteLine(
                $"Disposable Income Before Financing   : {disposableIncomeBeforeFinancing:N2} EGP");

            Console.WriteLine(
                $"Current Debt-to-Income Ratio         : {currentDtiRatio:N2}%");

            Console.WriteLine(
                $"Total Monthly Debt After Financing   : {totalMonthlyDebtAfterFinancing:N2} EGP");

            Console.WriteLine(
                $"Updated Debt-to-Income Ratio         : {updatedDtiRatio:N2}%");

            Console.WriteLine(
                $"Remaining Monthly Income             : {remainingMonthlyIncome:N2} EGP");

            Console.WriteLine("----------------------------------------------------------------------------------------------");


            // ==========================================
            // 19. FINANCING PLANS COMPARISON
            // ==========================================

            Console.WriteLine("FINANCING PLANS COMPARISON");

            Console.WriteLine(
                $"{"EGP",-35} {"Flat Interest",18} {"Reducing Balance",20} {"Difference",18}");

            Console.WriteLine(
                $"{"Monthly Installment",-35} {flatInstallment,18:N2} {reducingInstallment,20:N2} {installmentDifference,18:N2}");

            Console.WriteLine(
                $"{"Total Interest",-35} {flatTotalInterest,18:N2} {reducingTotalInterest,20:N2} {interestDifference,18:N2}");

            Console.WriteLine(
                $"{"Total Repayment",-35} {flatTotalRepayment,18:N2} {reducingTotalRepayment,20:N2} {repaymentDifference,18:N2}");

            Console.WriteLine();

            Console.WriteLine(
                $"Lower Total Cost                       : {lowerCostPlan}");

            Console.WriteLine("----------------------------------------------------------------------------------------------");


            // ==========================================
            // 20. RISK AND ELIGIBILITY
            // ==========================================

            Console.WriteLine("RISK AND ELIGIBILITY");

            Console.WriteLine(
                $"Risk Classification                   : {riskLevel}");

            Console.WriteLine(
                $"Application Decision                  : {(isApproved ? "APPROVED" : "REJECTED")}");

            if (!isApproved)
            {
                Console.WriteLine();

                Console.WriteLine("REJECTION REASONS");

                Console.WriteLine(rejectionReasons);
            }

            if (isApproved)
            {
                // ==========================================
                // 21. DISPLAY PAYMENT DATES
                // ==========================================

                Console.WriteLine(
                    $"First Payment Date                    : {firstPaymentDate:dd/MM/yyyy}");

                Console.WriteLine(
                    $"Final Payment Date                    : {finalPaymentDate:dd/MM/yyyy}");

                Console.WriteLine("----------------------------------------------------------------------------------------------");


                // ==========================================
                // 22. DISPLAY MONTHLY REPAYMENT SCHEDULE
                // ==========================================

                Console.WriteLine(
                    "MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");

                Console.WriteLine(
                    $"{"No.",4} {"Due Date",-12} {"Opening Balance",18} {"Payment",13} {"Interest",13} {"Principal",13} {"Closing Balance",18}");

                Console.WriteLine(
                    "----------------------------------------------------------------------------------------------");

                decimal openingBalance = requestedAmount;

                for (int month = 1;
                     month <= durationInMonths;
                     month++)
                {
                    // Calculate due date from original application date

                    DateOnly dueDate =
                        applicationDate.AddMonths(month);

                    // Calculate monthly interest

                    decimal monthlyInterest = Math.Round(
                        openingBalance * monthlyInterestRate,
                        2,
                        MidpointRounding.AwayFromZero
                    );

                    // Calculate monthly payment

                    decimal payment;

                    if (month == durationInMonths)
                    {
                        payment =
                            openingBalance + monthlyInterest;
                    }
                    else
                    {
                        payment = reducingInstallment;
                    }

                    // Calculate principal

                    decimal principal =
                        payment - monthlyInterest;

                    // Calculate closing balance

                    decimal closingBalance = Math.Round(
                        openingBalance - principal,
                        2,
                        MidpointRounding.AwayFromZero
                    );

                    // Ensure final balance is exactly zero

                    if (month == durationInMonths)
                    {
                        closingBalance = 0m;
                    }

                    // Display payment details

                    Console.WriteLine(
                        $"{month,4} " +
                        $"{dueDate.ToString("dd/MM/yyyy"),-12} " +
                        $"{openingBalance,18:N2} " +
                        $"{payment,13:N2} " +
                        $"{monthlyInterest,13:N2} " +
                        $"{principal,13:N2} " +
                        $"{closingBalance,18:N2}"
                    );

                    // Update balance for next month

                    openingBalance = closingBalance;
                }

                Console.WriteLine(
                    "----------------------------------------------------------------------------------------------");
            }

            Console.WriteLine(
                "==============================================================================================");
        }
    }
}
