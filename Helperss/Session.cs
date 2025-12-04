using Microsoft.AspNetCore.Http;

namespace Kursovaia.Helpers
{
    public static class Session
    {
        private const string UserIdKey = "UserId";
        private const string UsernameKey = "Username";

        public static void SetUserId(this ISession session, int userId)
        {
            session.SetInt32(UserIdKey, userId);
        }

        public static int? GetUserId(this ISession session)
        {
            return session.GetInt32(UserIdKey);
        }
        public static void SetUsername(this ISession session, string username)
        {
            session.SetString(UsernameKey, username);
        }

        public static string GetUsername(this ISession session)
        {
            return session.GetString(UsernameKey);
        }

        public static bool IsAuthenticated(this ISession session)
        {
            return session.GetUserId().HasValue;
        }

        public static void Logout(this ISession session)
        {
            session.Clear();
        }

        public static void Login(this ISession session, int userId, string username)
        {
            session.SetUserId(userId);
            session.SetUsername(username);
        }
    }
}