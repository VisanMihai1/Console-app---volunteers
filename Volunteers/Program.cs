using System;

namespace VolunteerManagement
{
    class MainProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n \n=== Sistem Management Voluntari ===");

            // Aici doar TESTĂM clasele pe care le-am făcut în celelalte fișiere
            Volunteer v1 = new Volunteer("Ion", "Popescu", "ion@email.com", "parolaBuna123", new DateTime(2000, 1, 1), "Str. Lalelelor 5", "Cluj", "Cluj");

            Console.WriteLine($"Welcome, {v1.DisplayName}!"); // Va afișa: Welcome, Ion!

            // Mai târziu, userul își pune un nickname din setările contului:
            v1.Nickname = "PopSky";
            Console.WriteLine($"Welcome back, {v1.DisplayName}!"); // Va afișa: Welcome back, PopSky!

            // Testăm logarea
            bool isLoginValid = v1.VerifyPassword("parolaBuna123");
            Console.WriteLine($"Login reușit: {isLoginValid}"); // True
        }
    }
}