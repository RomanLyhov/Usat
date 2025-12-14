using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gai
{
    public class AppState
    {
        public static bool IsOfficerMode { get; set; } = false;
        public static string CurrentUserName { get; set; } = "Гость";

        public static string UserRole
        {
            get
            {
                return IsOfficerMode ? "Сотрудник ГИБДД" : "Пользователь";
            }
        }
        public static bool CanEdit => IsOfficerMode;
    }
}
