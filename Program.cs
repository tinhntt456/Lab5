namespace Lab5
{
    using System;
    using System.Collections.Generic;

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; } // In production, use hashed passwords.
    }

    public class UserManager
    {
        private List<User> _users = new List<User>();

        public bool Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Username or password cannot be empty.");

            if (_users.Exists(u => u.Username == username))
                return false; // Username already exists.

            _users.Add(new User { Username = username, Password = password });
            return true;
        }

        public bool Login(string username, string password)
        {
            return _users.Exists(u => u.Username == username && u.Password == password);
        }
        public static void Main(string[] args)
        {
            var userManager = new UserManager();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Do you want to continue?");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option (1-4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter username: ");
                        string regUser = Console.ReadLine();
                        Console.Write("Enter password: ");
                        string regPass = Console.ReadLine();
                        try
                        {
                            bool registered = userManager.Register(regUser, regPass);
                            Console.WriteLine(registered ? "Registration successful!" : "Username already exists.");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "2":
                        Console.Write("Enter username: ");
                        string loginUser = Console.ReadLine();
                        Console.Write("Enter password: ");
                        string loginPass = Console.ReadLine();
                        bool loggedIn = userManager.Login(loginUser, loginPass);
                        Console.WriteLine(loggedIn ? "Login successful!" : "Invalid credentials.");
                        break;
                    case "3":
                        Console.Write("Do you want to continue? (y/n): ");
                        string cont = Console.ReadLine();
                        if (cont?.Trim().ToLower() != "y")
                            running = false;
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Please choose between 1 and 4.");
                        break;
                }
            }

            Console.WriteLine("Program ended.");
        }
    }
}
