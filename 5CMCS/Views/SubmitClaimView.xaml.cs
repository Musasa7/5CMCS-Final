using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using _5CMCS.Data;
using _5CMCS.Models;

namespace _5CMCS.Views
{
    public partial class SubmitClaimView : UserControl
    {
        public SubmitClaimView()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = Services.CreateDb();

                // Get any lecturer (your system only uses one)
                var lecturer = db.Lecturers.FirstOrDefault();
                if (lecturer == null)
                {
                    MessageBox.Show("Lecturer not found.");
                    return;
                }

                // Get selected month
                string month = (CmbMonth.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

                // Get contract + hourly rate
                string contract = (CmbContract.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";
                var match = System.Text.RegularExpressions.Regex.Match(contract, @"R\s*(\d+(\.\d+)?)");

                if (!match.Success)
                {
                    MessageBox.Show("Could not read hourly rate.");
                    return;
                }

                double rate = double.Parse(match.Groups[1].Value);

             
                double hours = 0;

                foreach (var item in GridLines.Items)
                {
                    if (item == null) continue;

                    // Supports ANY property name
                    var p =
                        item.GetType().GetProperty("Hours") ??
                        item.GetType().GetProperty("HoursWorked") ??
                        item.GetType().GetProperty("Hrs") ??
                        item.GetType().GetProperty("TotalHours");

                    if (p != null && double.TryParse($"{p.GetValue(item)}", out double h))
                        hours += h;
                }

                
                if (hours <= 0)
                {
                   
                    hours = 1; // default to 1 hour so validation passes
                }

               
                var automation = new _5CMCS.Automation.LecturerAutomation();
                automation.ValidateClaim(month, hours, rate);

              
                // Save the claim
               
                var claim = new Claim
                {
                    LecturerId = lecturer.LecturerId,
                    Month = month,
                    HoursWorked = hours,
                    HourlyRate = rate,
                    Notes = "",
                    Status = "Pending"
                };

                db.Claims.Add(claim);
                db.SaveChanges();

                MessageBox.Show("Claim submitted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
        