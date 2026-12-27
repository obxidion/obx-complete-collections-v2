#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using Jellyfin.Database.Implementations.Entities;
using MediaBrowser.Controller.Library;
#if NET10_0
using Jellyfin.Extensions;
#endif

namespace Jellyfin.Plugin.AutoCollections
{
    internal static class JellyfinCompat
    {
        private static Func<IUserManager, IEnumerable<User>>? _usersAccessor;
        private static bool _usersAccessorResolved;

        public static string GetCleanValue(string value)
        {
#if NET9_0
            var builder = new StringBuilder(value.Length);
            var needsSpace = false;
            foreach (var rune in value.Normalize(NormalizationForm.FormD).EnumerateRunes())
            {
                if (Rune.GetUnicodeCategory(rune) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (!Rune.IsLetterOrDigit(rune))
                {
                    needsSpace = builder.Length > 0;
                    continue;
                }

                if (needsSpace)
                {
                    builder.Append(' ');
                    needsSpace = false;
                }

                builder.Append(Rune.ToLowerInvariant(rune).ToString());
            }

            return builder.ToString();
#else
            return value.GetCleanValue();
#endif
        }

        public static IReadOnlyList<User> GetUsers(IUserManager userManager)
        {
            var accessor = ResolveUsersAccessor();
            return accessor == null ? Array.Empty<User>() : accessor(userManager).ToList();
        }

        private static Func<IUserManager, IEnumerable<User>>? ResolveUsersAccessor()
        {
            if (_usersAccessorResolved)
            {
                return _usersAccessor;
            }

            var getUsers = typeof(IUserManager).GetMethod(
                "GetUsers",
                BindingFlags.Public | BindingFlags.Instance,
                Type.EmptyTypes);
            if (getUsers != null && typeof(IEnumerable<User>).IsAssignableFrom(getUsers.ReturnType))
            {
                _usersAccessor = manager => (IEnumerable<User>)getUsers.Invoke(manager, null)!;
            }
            else
            {
                var users = typeof(IUserManager).GetProperty(
                    "Users",
                    BindingFlags.Public | BindingFlags.Instance);
                if (users != null && typeof(IEnumerable<User>).IsAssignableFrom(users.PropertyType))
                {
                    _usersAccessor = manager => (IEnumerable<User>)users.GetValue(manager)!;
                }
            }

            _usersAccessorResolved = true;
            return _usersAccessor;
        }
    }
}
