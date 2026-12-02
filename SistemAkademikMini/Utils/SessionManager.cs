using System;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Utils
{
    public static class SessionManager
    {
        public static Pengguna CurrentUser { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin =>
            CurrentUser != null && CurrentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        public static void Login(Pengguna user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
