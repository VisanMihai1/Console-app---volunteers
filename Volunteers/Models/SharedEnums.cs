using System;

namespace VolunteerManagement
{
    // 1. Definim rolurile posibile în sistem
    public enum UserRole
    {
        Admin,
        Coordinator,
        Volunteer
    }

    // 2. Definim rangurile voluntarilor
    public enum VolunteerRank
    {
        Novice,      // 0-20 ore
        Advanced,    // 21-50 ore
        Expert,      // 51-100 ore
        Master       // Peste 100 ore
    }
    public enum DietType
    {
        Normal,
        Vegan,
        Vegetarian
    }
}