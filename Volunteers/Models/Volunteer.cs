using System;

namespace VolunteerManagement
{
    // 4. Clasa Voluntar (copil) care moștenește tot din User
    public class Volunteer : User
    {
        // data de nastere & locatie (oras, judet-county)
        public DateTime DateOfBirth { get; init; } // Data de nastere
        private string _city;
        public string City
        {
            get { return _city; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Orasul nu poate fi gol");
                _city = value;
            }
        }
        private string _county;
        public string County
        {
            get { return _county; }
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Judetul nu poate fi gol");
                _county = value;
            }
        }
        // campuri optionale: dieta si experienta de voluntariat: orice voluntar dupa inrolare poate sa o scrie ulterior (default dieta: normala, experienta: fara experienta declarata)
        public DietType Diet { get; set; } = DietType.Normal;
        public string VolunteerExperience { get; set; } = "Fara experienta declarata";

        // Statistici voluntariat: TotalHours si rank
        public int TotalHours { get; private set; } = 0;
        public VolunteerRank Rank { get; private set; } = VolunteerRank.Novice;

        // aici trebuie vorbit cu GPT 
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }

        }
        private string _address;
        public string Address
        {
            get { return _address; }
            set
            {
                // Verificăm să nu fie null, goală sau doar spații goale
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Adresa nu poate fi goală!");
                }
                _address = value;
            }
        }




        // constructorul 
        public Volunteer(string firstName, string lastName, string email, string plainTextPassword, DateTime dateOfBirth, string address, string city, string county)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            DateOfBirth = dateOfBirth; // O salvăm aici!
            Address = address;
            City = city;
            County = county;
            Role = UserRole.Volunteer;

            // Setam parola folosind metoda securizata din clasa de baza (User)
            SetPassword(plainTextPassword);

            // Validăm vârsta la momentul înrolării folosind proprietatea calculată de mai sus!
            if (Age < 16)
            {
                throw new ArgumentException("Voluntarul trebuie să aibă minim 16 ani la momentul înscrierii!");
            }
        }
        // metoda pentru evenimentele 18+
        public int GetAgeAtDate(DateTime targetDate)
        {
            var age = targetDate.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > targetDate.AddYears(-age)) age--;
            return age;
        }
        // logica de ore si rang
        public void AddHours(int hoursWorked)
        {
            if (hoursWorked > 0)
            {
                TotalHours += hoursWorked;
                // Bonus: Aici vom putea apela și o metodă care să îi crească Rangul automat!
                switch (TotalHours)
                {
                    case >= 101:
                        Rank = VolunteerRank.Master;
                        break;
                    case >= 51:
                        Rank = VolunteerRank.Expert;
                        break;
                    case >= 21:
                        Rank = VolunteerRank.Advanced;
                        break;
                    default:
                        Rank = VolunteerRank.Novice;
                        break;
                }
            }
        }
    }
}