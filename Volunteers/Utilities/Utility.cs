using System;

namespace VolunteerManagement
{
    public static class Utility
    {
        private static Random random = new Random();

        public static string GenerateBadgeId()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            char l1 = chars[random.Next(chars.Length)];
            char l2 = chars[random.Next(chars.Length)];
            char l3 = chars[random.Next(chars.Length)];

            int numbers = random.Next(100000, 1000000);

            return $"{l1}{l2}{l3}{numbers}";
        }
    }
}