using System;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;

namespace VolunteerManagement
{
    // 3. Clasa de bază (părinte)
    public class User
    {
        // Acestea sunt Proprietăți (Properties) cu get și set. 
        // Sunt un standard în C# pentru a proteja datele.
        public Guid Id { get; init; } = Guid.NewGuid(); // Generează un ID unic automat
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        // aici plasam campurile noi pentru autentificare
        public string Nickname { get; set; }
        // aici stocam parola criptata, nu cea in clar!
        public string PasswordHash { get; private set; }
        public UserRole Role { get; set; }

        // Vom avea o proprietate inteligenta pentru afisare: "Welcome, [DisplayName]!"
        // Daca Nickname este gol, folosim FirstName
        public string DisplayName => string.IsNullOrWhiteSpace(Nickname) ? FirstName : Nickname;
        // Metoda securizata de a seta parola utilizatorilor
        public void SetPassword(string plainTextPassword)
        {
            if (string.IsNullOrWhiteSpace(plainTextPassword) || plainTextPassword.Length < 8)
            {
                throw new ArgumentException("Parola trebuie sa aiba minim 8 caractere!");
            }
            // simulare de hasing, cu SHA256 (in productie se numeste BCrypt sau Argon2)
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(plainTextPassword));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                PasswordHash = builder.ToString();
            }
        }
        // Metoda pentru a verifica parola la Login
        public bool VerifyPassword(string inputPassword)
        {
            // Hash-uim parola introdusă acum și o comparăm cu cea salvată
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(inputPassword));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return PasswordHash == builder.ToString();
            }
        }

        public string FullName => $"{FirstName} {LastName}"; // asta trebuie sters?
    }
}