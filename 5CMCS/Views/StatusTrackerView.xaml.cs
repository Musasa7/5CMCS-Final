using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using _5CMCS.Data;
using _5CMCS.Automation;

namespace _5CMCS.Views
{
    public partial class StatusTrackerView : UserControl
    {
        private ItemsControl? _items;
        private DataGrid? _grid;

        // HR Automation engine
        private HRAutomation _hr = new HRAutomation();

        private sealed class RowVM
        {
            public int ClaimId { get; set; }
            public string Lecturer { get; set; } = "";
            public string Month { get; set; } = "";
            public double TotalAmount { get; set; }
            public string Status { get; set; } = "";
            public string? Document { get; set; }
        }

        public StatusTrackerView()
        {
            InitializeComponent();
            Loaded += StatusTrackerView_Loaded;
        }

        private void StatusTrackerView_Loaded(object sender, RoutedEventArgs e)
        {
            _items = FindName("Timeline") as ItemsControl ?? _items;
            _grid = FindName("GridAll") as DataGrid ?? _grid;

            _items ??= FindFirst<ItemsControl>(this);
            _grid ??= FindFirst<DataGrid>(this);

            Refresh();
        }

        private void Refresh()
        {
            try
            {
                using var db = Services.CreateDb();

               
                var lecturer = db.Lecturers.FirstOrDefault();
                if (lecturer == null)
                {
                    MessageBox.Show("No lecturer found.");
                    return;
                }

                var rows = db.Claims
                    .Include(c => c.Lecturer)
                    .AsNoTracking()
                    .Where(c => c.LecturerId == lecturer.LecturerId)   // ⭐ KEY FIX
                    .OrderByDescending(c => c.ClaimId)
                    .Select(c => new RowVM
                    {
                        ClaimId = c.ClaimId,
                        Lecturer = c.Lecturer != null ? c.Lecturer.Name : "",
                        Month = c.Month,
                        TotalAmount = Math.Round(c.HoursWorked * c.HourlyRate, 2),
                        Status = c.Status,
                        Document = c.DocumentName
                    })
                    .ToList();

                if (_grid != null) _grid.ItemsSource = rows;
                if (_items != null) _items.ItemsSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load claim statuses:\n{ex.Message}",
                    "Status Tracker", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // HR REPORT (optional)
        private void GenerateHRReport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var approved = _hr.GetApprovedClaims();

                if (approved.Count == 0)
                {
                    MessageBox.Show("No approved claims found.");
                    return;
                }

                double totalHours = _hr.CalculateTotalHours(approved);
                double totalPay = _hr.CalculateTotalToPay(approved);

                MessageBox.Show(
                    $"HR Report\n\n" +
                    $"Approved Claims: {approved.Count}\n" +
                    $"Total Hours: {totalHours}\n" +
                    $"Total Pay: R {totalPay:0.00}",
                    "HR Report",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate HR Report:\n{ex.Message}",
                    "HR Report", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // MARK AS PAID
        private void MarkPaid_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var row = _grid?.SelectedItem as RowVM;

                if (row == null)
                {
                    MessageBox.Show("Please select a claim first.");
                    return;
                }

                _hr.MarkAsPaid(row.ClaimId);

                MessageBox.Show($"Claim #{row.ClaimId} marked as PAID.",
                    "HR Payment", MessageBoxButton.OK, MessageBoxImage.Information);

                Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update payment status:\n{ex.Message}",
                    "HR Payment", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static T? FindFirst<T>(DependencyObject root) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);

                if (child is T t)
                    return t;

                var nested = FindFirst<T>(child);
                if (nested != null)
                    return nested;
            }
            return null;
        }
    }
}