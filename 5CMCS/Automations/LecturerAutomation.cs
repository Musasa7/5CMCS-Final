using System;

namespace _5CMCS.Automation
{
    public class LecturerAutomation
    {
        // Calculates total amount for a claim
        public double CalculateTotal(double hours, double rate)
        {
            if (hours < 0)
                throw new ArgumentException("Hours cannot be negative.");

            if (rate <= 0)
                throw new ArgumentException("Hourly rate must be greater than zero.");

            return Math.Round(hours * rate, 2);
        }

        // Validates claim field values
        public void ValidateClaim(string month, double hours, double rate)
        {
            if (string.IsNullOrWhiteSpace(month))
                throw new ArgumentException("Month is required (YYYY-MM).");

            if (!System.Text.RegularExpressions.Regex.IsMatch(month, @"^\d{4}-\d{2}$"))
                throw new ArgumentException("Month must use format YYYY-MM.");

            if (hours <= 0)
                throw new ArgumentException("Hours must be greater than 0.");

            if (hours > 176)
                throw new ArgumentException("Hours cannot exceed 176 per month.");

            if (rate <= 0)
                throw new ArgumentException("Rate must be greater than 0.");
        }

        // Sums the Hours column from DataGrid rows
        public double SumLinesTotalHours(System.Collections.IEnumerable items)
        {
            double totalHours = 0;

            foreach (var item in items)
            {
                if (item == null)
                    continue;

                var prop = item.GetType().GetProperty("Hours");

                if (prop != null)
                {
                    if (double.TryParse($"{prop.GetValue(item)}", out double value))
                        totalHours += value;
                }
            }

            return totalHours;
        }
    }
}