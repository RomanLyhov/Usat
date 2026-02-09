using System;

namespace Gai.Service
{
    public static class UserManager
    {
        public static bool IsPoliceOfficer { get; private set; }
        public static string CurrentUserRole { get; private set; }

        static UserManager()
        {
            // По умолчанию - обычный пользователь
            IsPoliceOfficer = false;
            CurrentUserRole = "User";
        }

        public static void LoginAsPoliceOfficer()
        {
            IsPoliceOfficer = true;
            CurrentUserRole = "PoliceOfficer";
        }

        public static void LoginAsUser()
        {
            IsPoliceOfficer = false;
            CurrentUserRole = "User";
        }

        public static void Logout()
        {
            IsPoliceOfficer = false;
            CurrentUserRole = "User";
        }
    }
}