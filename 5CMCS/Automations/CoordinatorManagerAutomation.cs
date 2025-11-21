using System.Linq;
using System.Text;
using _5CMCS.Data;
using _5CMCS.Models;
using Microsoft.EntityFrameworkCore;

namespace _5CMCS.Automation
{
    public class CoordinatorManagerAutomation
    {
        // Runs automated verification checks for coordinators & managers
        public string RunVerificationChecks(Claim claim)
        {
            if (claim == null)
                return "No claim selected.";

            var sb = new StringBuilder();

            // Basic hour rules
            if (claim.HoursWorked <= 0)
                sb.AppendLine("- Hours must be greater than 0.");

            if (claim.HoursWorked > 176)
                sb.AppendLine("- Hours exceed monthly maximum (176).");

            // Duplicate claim check
            using (var db = Services.CreateDb())
            {
                var duplicate = db.Claims.AsNoTracking()
                    .FirstOrDefault(c =>
                        c.ClaimId != claim.ClaimId &&
                        c.LecturerId == claim.LecturerId &&
                        c.Month == claim.Month &&
                        c.HoursWorked == claim.HoursWorked &&
                        c.HourlyRate == claim.HourlyRate);

                if (duplicate != null)
                    sb.AppendLine($"- Duplicate claim detected (Claim #{duplicate.ClaimId}).");
            }

            // Missing notes
            if (string.IsNullOrWhiteSpace(claim.Notes))
                sb.AppendLine("- Notes were not provided.");

            return sb.ToString().Trim();
        }

        // Update status value
        public void SetStatus(Claim claim, string newStatus)
        {
            if (claim != null)
                claim.Status = newStatus;
        }
    }
}