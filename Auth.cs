using System;
using System.Collections.Generic;

namespace masterpol1
{
	public enum UserRole
	{
		Администратор,
		Менеджер,
		Поставщик,
		Партнёр
	}

	public static class AuthService
	{
		private static readonly Dictionary<string, (string Password, UserRole Role)> users =
			new Dictionary<string, (string, UserRole)>(StringComparer.OrdinalIgnoreCase)
			{
				{"admin", ("admin", UserRole.Администратор)},
				{"manager", ("manager", UserRole.Менеджер)},
				{"post", ("post", UserRole.Поставщик)},
				{"partner", ("123", UserRole.Партнёр)}
			};

		public static bool TryAuthenticate(string login, string password, out UserRole role)
		{
			role = default;
			if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
				return false;

			if (users.TryGetValue(login.Trim(), out var entry) && entry.Password == password)
			{
				role = entry.Role;
				return true;
			}

			return false;
		}
	}

	public static class UserSession
	{
		public static string Login { get; private set; }
		public static UserRole Role { get; private set; }
		public static bool IsAuthenticated { get; private set; }

		public static void SignIn(string login, UserRole role)
		{
			Login = login;
			Role = role;
			IsAuthenticated = true;
		}

		public static void SignOut()
		{
			Login = null;
			IsAuthenticated = false;
		}
	}
}


