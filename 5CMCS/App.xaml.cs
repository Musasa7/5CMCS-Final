using System.Linq;
using System.Windows;
using Microsoft.VisualBasic;     // for Interaction.InputBox
using _5CMCS.Data;
using _5CMCS.Models;
using Microsoft.EntityFrameworkCore;

namespace _5CMCS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Applying the migrations and seed a lecturer if none exists (short-lived context)
            using (var db = Services.CreateDb())
            {
                db.Database.Migrate();

                if (!db.Lecturers.Any())
                {
                    string name = Interaction.InputBox("Enter Lecturer Name:", "Add Lecturer");
                    string email = Interaction.InputBox("Enter Lecturer Email:", "Add Lecturer");
                    if (string.IsNullOrWhiteSpace(name)) name = " ";
                    if (string.IsNullOrWhiteSpace(email)) email = " ";

                    db.Lecturers.Add(new Lecturer { Name = name, Email = email });
                    db.SaveChanges();
                }
            }

            // Your existing login & main window flow
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var login = new LoginWindow();
            var ok = login.ShowDialog() == true;
            if (!ok) { Shutdown(); return; }

            var main = new MainWindow();
            MainWindow = main;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            main.Show();
        }
    }
}