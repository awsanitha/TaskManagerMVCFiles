using DataAccess.Entities;
using DataAccess.Services;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace TaskManagerMVC.Models
{
    public static class AuthenticationManager
    {
        private static IHttpContextAccessor _httpContextAccessor;
        
        public static void Initialize(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public static User LoggedUser
        {
            get
            {
                if (_httpContextAccessor?.HttpContext?.Session == null)
                    return null;

                var session = _httpContextAccessor.HttpContext.Session;
                
                if (!session.Keys.Contains("LoggedUser"))
                {
                    session.SetString("LoggedUser", "");
                }

                var authService = new AuthenticationService();
                return authService.LoggedUser;
            }
        }

        public static void Login(string username, string password)
        {
            if (_httpContextAccessor?.HttpContext?.Session == null)
                return;

            var authService = new AuthenticationService();
            authService.AuthenticateUser(username, password);
            
            _httpContextAccessor.HttpContext.Session.SetString("LoggedUser", username);
        }

        public static void Logout()
        {
            if (_httpContextAccessor?.HttpContext?.Session != null)
            {
                _httpContextAccessor.HttpContext.Session.Remove("LoggedUser");
            }
        }
    }
}
