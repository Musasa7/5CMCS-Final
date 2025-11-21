using System.Collections.Generic;
using System.Linq;
using _5CMCS.Data;
using _5CMCS.Models;
using Microsoft.EntityFrameworkCore;

namespace _5CMCS.Automation
{
    public class HRAutomation
    {
        // Gets approved claims from DB
        public List<Claim> GetApprovedClaims(string? month = null)
        {
            using var db = Services.CreateDb();

            var query = db.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.Status == "Approved");

            if (!string.IsNullOrWhiteSpace(month))
                query = query.Where(c => c.Month == month);

            return query.ToList();
        }

        public double CalculateTotalToPay(IEnumerable<Claim> list)
            => list.Sum(c => c.HoursWorked * c.HourlyRate);

        public double CalculateTotalHours(IEnumerable<Claim> list)
            => list.Sum(c => c.HoursWorked);

        public void MarkAsPaid(int id)
        {
            using var db = Services.CreateDb();
            var claim = db.Claims.Find(id);

            if (claim != null)
            {
                claim.Status = "Paid";
                db.SaveChanges();
            }
        }
    }
}