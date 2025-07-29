

using Todoo_List.Data;
using Todoo_List.Entities;
using Todoo_List.Helper;

namespace Todo_List.Helper
{
    public class UserService
    {
        private static void _AddUser(string fName, string lName, string email, string userName, string password, string phone)
        {
            using (var context = new AppDbContext())
            {
                
                var user = new User
                {
                    FName = fName,
                    LName = lName,
                    Email = email,
                    UserName = userName,
                    Password = password,
                    Phone = phone
                };

                context.Users.Add(user);

                StringExtensions.UserDetailsWithOutId(user);

                var confirmation = StringExtensions.Confirmation("Do you want to save this user ? (y / n) :");

                if (confirmation == "y")
                {
                    
                    context.SaveChanges();

                    StringExtensions.Successfull($"User '{user.Id}' added successfully.");

                    UserSession.Login(user.Id, user.UserName);
                }
                else
                {
                    StringExtensions.Error($"User '{user.FullName}' addition cancelled.");
                }
            }
        }
        private static void _UpdatePasswordUser() 
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return;
                }

                string password = StringExtensions.ReadString("Enter New Password  : ");
                StringExtensions.ValidatePassword(password);

                string confirmpassword = StringExtensions.ReadString("Confirmation Password  : ");

                if(password != confirmpassword)
                {
                    StringExtensions.Error("Passwords do not Match. Please try again.");
                    return;
                }

                var confirmation = StringExtensions.Confirmation("Do you want to Update Password this User? (y/n): ");

                if (confirmation == "y")
                {
                    user.Password = password;

                    context.SaveChanges();

                    StringExtensions.Successfull($"Password For User '{user.FullName}' Updated Successfully");

                }
                else
                {
                    StringExtensions.Error($"Password For User '{user.FullName}' Updated Cancelled");
                    
                }

                
            }
        }
        private static void _UpdateEmailUser()
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return;
                }

                string email = StringExtensions.ReadString("Enter New Email  : ");
                StringExtensions.ValidateEmail(email);

                var confirmation = StringExtensions.Confirmation("Do you want to Update Email this User? (y/n): ");

                if (confirmation == "y")
                {
                    user.Email = email;

                    context.SaveChanges();
                    StringExtensions.Successfull($"Email For User '{user.FullName}' Updated Successfully");
                }
                else
                {
                    StringExtensions.Error($"Email For User '{user.FullName}' Updated Cancelled");
                }
            }
        }
        private static void _UpdateUserNameUser()
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return; 
                }

                string userName = StringExtensions.ReadString("Enter New UserName  : ");

                var confirmation = StringExtensions.Confirmation("Do you want to Update UserName this User? (y/n): ");

                if (confirmation == "y")
                {
                    user.UserName = userName;

                    context.SaveChanges();
                    StringExtensions.Successfull($"UserName For User '{user.FullName}' Updated Successfully");
                    UserSession.Login(user.Id, user.UserName); 
                }
                else
                {
                    StringExtensions.Error($"UserName For User '{user.FullName}' Updated Cancelled");
                }
            }
        }
        private static void _UpdatePhoneUser()
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return;
                }

                string phone = StringExtensions.ReadString("Enter New Phone  : ");

                var confirmation = StringExtensions.Confirmation("Do you want to Update Email this User? (y/n): ");

                if (confirmation == "y")
                {
                    user.Phone = phone;

                    context.SaveChanges();
                    StringExtensions.Successfull($"Phone For User '{user.FullName}' Updated Successfully");
                }
                else
                {
                    StringExtensions.Error($"Phone For User '{user.FullName}' Updated Cancelled");
                }
            }
        }
        private static void _RemoveUser() 
        {
            using (var context = new AppDbContext())
            {
                var user =context.Users.FirstOrDefault(u=>u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return;
                }

                context.Users.Remove(user);

                StringExtensions.UserDetailsWithId(user);

                var confirmation = StringExtensions.Confirmation("Do you want to remove this user ? (y / n) :");

                if (confirmation == "y")
                {
                    context.SaveChanges();
                    StringExtensions.Successfull($"User '{user.FullName}' removed successfully.");
                    UserSession.Login(0, ""); // Clear session after removal
                    GUI.ShowPrincipalScreen();
                }
                else
                {
                    StringExtensions.Error($"User '{user.FullName}' removal cancelled.");
                }
            }
        }
        private static void _GetUserList() 
        {
            using (var context = new AppDbContext())
            {
                var users = context.Users
                      .Select(u => new {
                      u.Id,
                      u.FullName,
                      u.Email,
                      MissionCount = context.Missions.Count(m => m.UserId == u.Id)
                      }).ToList();
                     
                if (!users.Any())
                {
                    StringExtensions.Error("No Users found in the Database.");
                    return;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkCyan;

                    
                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine($"║{"USER LIST".PadLeft(40).PadRight(77)}║");
                    Console.WriteLine("╠════════╤══════════════════════════╤══════════════════════════╤══════════════╣");
                    Console.WriteLine("║   ID   │ Full Name                │ Email                    │ Missions     ║");
                    Console.WriteLine("╠════════╪══════════════════════════╪══════════════════════════╪══════════════╣");

                    
                    foreach (var user in users)
                    {
                        Console.Write($"║ {user.Id.ToString().PadRight(6)} │ ");
                        Console.Write($"{user.FullName.Truncate(22).PadRight(24)} │ ");
                        Console.Write($"{user.Email.Truncate(22).PadRight(24)} │ ");
                        Console.WriteLine($"{user.MissionCount.ToString().PadRight(12)} ║");
                    }

                    
                    Console.WriteLine("╚════════╧══════════════════════════╧══════════════════════════╧══════════════╝");
                    Console.ResetColor();
                }

            }
        }
        private static void _GetUserById() 
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);
                //var missions = context.Missions.FirstOrDefault(u => u.UserId == userId);

                if (user == null)
                {
                    StringExtensions.Error($"User with ID {UserSession.CurrentUserId} not found.");
                    return;
                }

                StringExtensions.UserDetailsWithId(user);
            }
        }

        //===================================================
        public static void PrintAddUser()
        {

            StringExtensions.PrintCenteredBox("         Add New User      ", ConsoleColor.DarkMagenta);

            var (fName, lName, email, userName, password, phone) = StringExtensions.ReadUserInfo();

            _AddUser(fName, lName, email, userName, password, phone);
        }
        public static void PrintRemoveUser()
        {

            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Remove User        ", ConsoleColor.DarkMagenta);

            _RemoveUser();
        }
        public static void PrintListUser()
        {
            StringExtensions.PrintCenteredBox("          User List        ", ConsoleColor.DarkMagenta);
            _GetUserList();
        }
        public static void PrintFindUser()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("            User           ", ConsoleColor.DarkMagenta);

            _GetUserById();
        }
        public static void PrintUpdatePasswordUser()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("      Update User Password ", ConsoleColor.DarkMagenta);
            
            _UpdatePasswordUser();
        }
        public static void PrintUpdateEmailUser()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("      Update User Email    ", ConsoleColor.DarkMagenta);
            
            _UpdateEmailUser();
        }
        public static void PrintUpdateUserNameUser()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("      Update User UserName ", ConsoleColor.DarkMagenta);
            
            _UpdateUserNameUser();
        }
        public static void PrintUpdatePhoneUser()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("      Update User Phone    ", ConsoleColor.DarkMagenta);
            
            _UpdatePhoneUser();
        }
    }
}
