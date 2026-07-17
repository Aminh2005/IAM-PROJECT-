using System;
using System.Collections.Generic;

namespace IAM_Project
{
    class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

        public User(string username, string password, string role)
        {
            Username = username;
            Password = password;
            Role = role;
        }
    }

    class Program
    {
        static Dictionary<string, User> users = new Dictionary<string, User>()
        {
            { "ammar", new User("ammar", "amm123", "User") },
            { "huzaifa", new User("huzaifa", "huzi", "User") },
            { "amin", new User("amin", "amin123", "Admin") },
            { "jazzy", new User("jazzy", "jz123", "Guest") }
        };

        static Dictionary<string, int> loginAttempts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        static HashSet<string> lockedAccounts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static List<string> Logs = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("=======Identity & Access Management=======");
            Console.WriteLine("==========================================");

            while (true)
            {

                Console.Write("\nEnter Username: ");
                string? username = Console.ReadLine()?.Trim();

                Console.Write("Enter Password: ");
                string? password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    LogAction("SYSTEM", "Login Attempt Failed: Empty credentials.");
                    Console.WriteLine("\n[Access Denied] username or password cannot be empty.");
                    continue;
                }

                if (lockedAccounts.Contains(username))
                {
                    LogAction(username, "Login Blocked: Account is currently LOCKED.");
                    Console.WriteLine("\n[ACCESS DENIED] This account is locked! Contact Admin.");
                    ContinuePrompt();
                    continue;
                }

                if (Authenticate(username, password))
                {
                    loginAttempts[username] = 0;
                    string role = users[username].Role;
                    LogAction(username, $"Login Successful. Role Assigned: {role}");

                    Console.Clear();
                    Console.WriteLine($"\n[!] Welcome back, {username}! Role: {role}");
                    ShowMenu(username, role);
                }
                else
                {
                    HandleFailedAttempt(username);
                }
            }
        }

        static bool Authenticate(string username, string password)
        {
            return users.TryGetValue(username, out var user) && user.Password == password;
        }

        static void HandleFailedAttempt(string username)
        {
            if (users.ContainsKey(username))
            {
                if (!loginAttempts.ContainsKey(username)) loginAttempts[username] = 0;

                loginAttempts[username]++;
                int remaining = 3 - loginAttempts[username];

                LogAction(username, $"Login Failed. Attempt count: {loginAttempts[username]}");

                if (loginAttempts[username] >= 3)
                {
                    lockedAccounts.Add(username);
                    LogAction(username, "SECURITY ALERT: Account status changed to LOCKED.");
                    Console.WriteLine("\n[CRITICAL] Wrong password 3 times! Your account is now LOCKED.");
                }
                else
                {
                    Console.WriteLine($"\n[Access Denied] Invalid password. You have {remaining} attempts left.");
                }
            }
            else
            {
                LogAction("Unknown", $"Invalid login attempt for non-existing user: {username}");
                Console.WriteLine("\n[Access Denied] User does not exist.");
            }
        }

        private static void LogAction(string user, string action)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Logs.Add($"[{timestamp}] User: {user} | Action: {action}");
        }

        static void ShowMenu(string username, string role)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine($"\n=== {role} Menu ===");
                switch (role)
                {
                    case "Admin":
                        Console.WriteLine("\n1. Create New User");
                        Console.WriteLine("2. Delete A User");
                        Console.WriteLine("3. Unlock A Locked Account");
                        Console.WriteLine("4. View System Logs");
                        Console.WriteLine("5. Logout");
                        break;
                    case "User":
                        Console.WriteLine("\n1. View Profile");
                        Console.WriteLine("2. Change Password");
                        Console.WriteLine("3. Logout");
                        break;
                    case "Guest":
                        Console.WriteLine("\n1. Read Only Access");
                        Console.WriteLine("2. Logout");
                        break;
                }

                Console.Write("\nSelect an option: ");
                string? choice = Console.ReadLine();

                if (role == "Admin") running = HandleAdminChoice(choice, username);
                else if (role == "User") running = HandleUserChoice(choice, username);
                else if (role == "Guest") running = HandleGuestChoice(choice, username);

                if (!running)
                {
                    LogAction(username, "Logged out of the system.");
                    Console.Clear();
                    Console.WriteLine("\n[Logged Out] Returning to login screen...");
                }
            }
        }

        static bool HandleAdminChoice(string? choice, string adminUser)
        {
            switch (choice)
            {
                case "1":
                    Console.Write("\nEnter new username to create: ");
                    string? newUser = Console.ReadLine()?.Trim();
                    Console.Write("Enter password: ");
                    string? newPass = Console.ReadLine();
                    Console.Write("Enter role (Admin/User/Guest): ");
                    string? newRole = Console.ReadLine()?.Trim();

                    if (string.IsNullOrWhiteSpace(newUser) || string.IsNullOrWhiteSpace(newPass) || string.IsNullOrWhiteSpace(newRole))
                    {
                        Console.WriteLine("\nUPR cannot be empty!");
                    }
                    else if (users.ContainsKey(newUser))
                    {
                        Console.WriteLine("\n[Error] User already exists!");
                    }
                    else if (newRole == "Admin" || newRole == "User" || newRole == "Guest")
                    {
                        users[newUser] = new User(newUser, newPass, newRole);
                        LogAction(adminUser, $"Created new user: {newUser} ({newRole})");
                        Console.WriteLine($"\nUser '{newUser}' successfully created!");
                    }
                    else Console.WriteLine("\nInvalid Role! Choose Admin, User, or Guest.");

                    ContinuePrompt();
                    return true;

                case "2":
                    Console.Write("\nEnter username to DELETE: ");
                    string? userToDelete = Console.ReadLine()?.Trim();

                    if (string.Equals(userToDelete, adminUser, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("\n[Error] You cannot delete your own admin account!");
                    }
                    else if (users.ContainsKey(userToDelete ?? ""))
                    {
                        users.Remove(userToDelete!);
                        lockedAccounts.Remove(userToDelete!);
                        loginAttempts.Remove(userToDelete!);
                        LogAction(adminUser, $"Deleted user account: {userToDelete}");
                        Console.WriteLine($"\nUser '{userToDelete}' has been permanently removed.");
                    }
                    else Console.WriteLine("\nUser not found.");

                    ContinuePrompt();
                    return true;

                case "3":
                    Console.WriteLine("\n--- Currently Locked Accounts ---");
                    if (lockedAccounts.Count == 0) Console.WriteLine("None.");
                    foreach (var acc in lockedAccounts) Console.WriteLine($"- {acc}");

                    Console.Write("\nEnter username to UNLOCK: ");
                    string? userToUnlock = Console.ReadLine()?.Trim();

                    if (lockedAccounts.Contains(userToUnlock ?? ""))
                    {
                        lockedAccounts.Remove(userToUnlock!);
                        loginAttempts[userToUnlock!] = 0;
                        LogAction(adminUser, $"Unlocked user account: {userToUnlock}");
                        Console.WriteLine($"\nUser '{userToUnlock}' is now UNLOCKED.");
                    }
                    else Console.WriteLine("\nThis user is not locked or doesn't exist.");

                    ContinuePrompt();
                    return true;

                case "4":
                    Console.WriteLine("\n--- System Logs ---");
                    foreach (var log in Logs) Console.WriteLine(log);
                    ContinuePrompt();
                    return true;

                case "5":
                    return false;

                default:
                    Console.WriteLine("\nInvalid option! Please try again.");
                    return true;
            }
        }

        static bool HandleUserChoice(string? choice, string username)
        {
            if (choice == "1")
            {
                Console.WriteLine($"\n[Profile] Username: {username} | Permissions: Standard User Access");
                ContinuePrompt();
                return true;
            }
            else if (choice == "2")
            {
                Console.Write("\nEnter new password: ");
                string? newPass = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newPass))
                {
                    users[username].Password = newPass;
                    LogAction(username, "Changed account password.");
                    Console.WriteLine("Password updated successfully.");
                }
                ContinuePrompt();
                return true;
            }
            else if (choice == "3") return false;

            Console.WriteLine("\nInvalid option!");
            return true;
        }

        static bool HandleGuestChoice(string? choice, string username)
        {
            if (choice == "1")
            {
                Console.WriteLine("\n[Read-Only] Viewing public landing dashboard.");
                LogAction(username, "Accessed read-only dashboard view.");
                ContinuePrompt();
                return true;
            }
            else if (choice == "2") return false;

            Console.WriteLine("\nInvalid option!");
            return true;
        }

        static void ContinuePrompt()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
