using Todoo_List.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Todoo_List.Helper
{
    public static class StringExtensions
    {

        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3);
        }

        public static bool ConfirmReturnToMenu()
        {
            return Console.ReadKey().Key == ConsoleKey.Enter || Console.ReadKey().Key == ConsoleKey.Spacebar;
        }

        public static void PrintCenteredBox(string title, ConsoleColor color)
        {
            //int boxWidth = 26;
            //int leftPadding = (Console.WindowWidth - boxWidth) / 2;

            Console.ForegroundColor = color;

            Console.WriteLine("\t\t\t\t\t\t "+ "╔═════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t\t "+ $"║       {title.PadRight(16)}           ║");
            Console.WriteLine("\t\t\t\t\t\t "+ "╚═════════════════════════════════════════════╝");

            Console.ResetColor();
        }

        public static void PrintCenteredBoxWithCurrentUserAndDateNow(string title, ConsoleColor color)
        {
            int boxWidth = 26;
            int leftPadding = (Console.WindowWidth - boxWidth) / 2;

            Console.ForegroundColor = color;

            Console.WriteLine("\t\t\t\t\t       " + "╔═════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t       " + $"║       {title.PadRight(16)}           ║");
            Console.WriteLine("\t\t\t\t\t       " + "╚═════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\t\t\t\t\t       " + $"User: {(UserSession.CurrentUserName.ToString()?? "")}");
            Console.WriteLine("\t\t\t\t\t       " + $"Date: {DateTime.Now}");
            Console.WriteLine("\t\t\t\t\t       " + "------------------------------------------------");
            Console.ResetColor();
        }

        public static string Confirmation(string title)
        {
            string confirmation = "";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\n\n" + title);
            confirmation = Console.ReadLine().ToLower();
            Console.ResetColor();

            return confirmation;
        }

        public static void UserDetailsWithId(User user)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            int boxWidth = 50;

            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║{"USER DETAILS".PadLeft((boxWidth + "USER DETAILS".Length) / 2).PadRight(boxWidth)}║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"║ {"ID",-15}: {user.Id.ToString().PadRight(30)}  ║");
            Console.WriteLine($"║ {"Full Name",-15}: {user.FullName.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Email",-15}: {user.Email.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Username",-15}: {user.UserName.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Phone",-15}: {user.Phone.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void UserDetailsWithOutId(User user)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            int boxWidth = 50;

            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║{"USER DETAILS".PadLeft((boxWidth + "USER DETAILS".Length) / 2).PadRight(boxWidth)}║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"║ {"Full Name",-15}: {user.FullName.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Email",-15}: {user.Email.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Username",-15}: {user.UserName.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine($"║ {"Phone",-15}: {user.Phone.Truncate(30).PadRight(30)}  ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void MissionDetails(Mission mission, User user)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            int boxWidth = 50;
            Console.WriteLine("╔══════════════════════════════════════════════════╗");
            Console.WriteLine($"║{"Mission Details".PadLeft((boxWidth + "Mission Details".Length) / 2).PadRight(boxWidth)}║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"║ {"User",-15}: {user.UserName,-30}  ║");
            Console.WriteLine($"║ {"Email",-15}: {user.Email,-30}  ║");
            Console.WriteLine("╠══════════════════════════════════════════════════╣");
            Console.WriteLine($"║ {"Title",-15}: {mission.Title,-30}  ║");
            Console.WriteLine($"║ {"Description",-15}: {mission.Description.Truncate(30),-30}  ║");
            Console.WriteLine($"║ {"Created",-15}: {mission.CreatedAt:yyyy-MM-dd}                      ║");
            Console.WriteLine($"║ {"Deadline",-15}: {mission.Deadline:yyyy-MM-dd}                      ║");
            Console.WriteLine("╚══════════════════════════════════════════════════╝");
            Console.ResetColor();

        }

        public static ( string, string, DateTime) ReadMissionInfo()
        {
            
            string title = ReadString("Enter Mission Title        : ");

            string description = ReadString("Enter Mission Description  : ");

            DateTime deadline = ReadDateTime("Enter Deadline (YYYY-MM-DD): ");

            return ( title, description, deadline);
        }

        public static (string, string, string, string, string, string) ReadUserInfo()
        {
            string fName = ReadString("Enter First Name: ");

            string lName = ReadString("Enter Last Name : ");

            string email = ReadString("Enter Email     : ");
            ValidateEmail(email);

            string userName = ReadString("Enter Username  : ");

            string password = ReadString("Enter Password  : ");
            ValidatePassword(password);

            string phone = ReadString("Enter Phone     : ");

            return (fName, lName, email, userName, password, phone);
        }

        public static void Successfull(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("\n\n" + title);
            Console.ResetColor();
        }

        public static void Error(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write("\n" + title);
            Console.ResetColor();
        }

        public static int ReadInt(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write(title);
            Console.ResetColor();
            int userId;
            do
            {
                if (!int.TryParse(Console.ReadLine(), out userId))
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Invalid User ID. Please enter a valid number.");
                    Console.ResetColor();
                }

            } while (userId <= 0);

            return userId;
        }

        public static int ReadIntNumberBetween(int From, int To, string title, string ErrorMessage = "Number is not within range, Enter again:\n")
        {
            int Number = ReadInt(title);

            while (!(Number >= From && Number <= To))
            {
                Error("\t" +ErrorMessage);
                Number = ReadInt(string.Empty);
            }
            return Number;
        }

        public static string ReadString(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write(title);
            Console.ResetColor();
            string ReadAnyString = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(ReadAnyString))
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Input cannot be empty. Please try again.");
                Console.ResetColor();
                return ReadString(title); // Recursively call until a valid input is provided
            }
            return ReadAnyString;
        }

        public static DateTime ReadDateTime(string title)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write(title);
            Console.ResetColor();

            if (!DateTime.TryParse(Console.ReadLine(), out DateTime deadline) || deadline <= DateTime.Now)
            {
                deadline = DateTime.Now.AddDays(1); // Default to 1 day from now
            }

            return deadline;
        }

        public static void ValidateEmail(string email)
        {
            while (!email.Contains("@") || !email.Contains("."))
            {
                Error("Invalid email format");
                email = ReadString("Pelese Enter Email Again: ");
            }
        }

        public static void ValidatePassword(string password)
        {
            while (password.Length < 6 || password.Length > 6)
            {
                Error("Password must be at least 6 characters");
                password = ReadString("\nPelese Enter Password Again: ");
            }
        }

    }
}
