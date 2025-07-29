
using Todo_List.Helper;
using Todoo_List.Data;
using Todoo_List.Enum;

namespace Todoo_List.Helper
{
    public partial class GUI
    {
        private static bool _Login()
        {
            using (var context = new AppDbContext())
            {
                bool LoginFaild = false;
                short FaildLoginCount = 0;
                string emailORuserName, password;
                do
                {

                    if (LoginFaild)
                    {
                        FaildLoginCount++;
                        StringExtensions.Error("Invlaid (Username || Email)/Password!");
                        Console.WriteLine($"\n\tYou have {3 - FaildLoginCount} Trial(s) to login.");
                    }

                    if (FaildLoginCount == 3)
                    {
                        Console.WriteLine("\nYour are Locked after 3 faild trails \n\n");
                        return false;
                    }

                    emailORuserName = StringExtensions.ReadString("\nEnter Email Or Username   : ");

                    password = StringExtensions.ReadString("Enter Password            : ");

                    var user = context.Users.FirstOrDefault(u => (u.UserName == emailORuserName || u.Email == emailORuserName) && u.Password == password);

                    if (user != null)
                    {
                        UserSession.Login(user.Id, user.UserName); // حفظ بيانات الجلسة
                        LoginFaild = true;
                        break;
                    }

                    LoginFaild = user == null;
                } while (LoginFaild);


                return true;
            }
        }
        private static bool _LoginScreen()
        {
            //Console.Clear();
            //Console.WriteLine("Welcome to Todoo List Application\n\n");
            StringExtensions.PrintCenteredBox("         Login Screen\t    ", ConsoleColor.DarkMagenta);

            if (_Login())
            {

                StringExtensions.Successfull("Login Successfully!\n\n");
                Thread.Sleep(1500);
                Console.Clear();
                ShowTasksMenu();
                return true;
            }
            else
            {
                //Console.Clear();
                StringExtensions.Error("Login Failed!\n\n");
                return false;
            }
        }
        private static void _PerformPrincipalScreen(PrincipalScreenChoices principalScreenChoices)
        {
            switch (principalScreenChoices)
            {
                case PrincipalScreenChoices.Login:
                    Console.Clear();
                    while (true) 
                    {
                        if (!_LoginScreen())
                        {
                            break;
                        }
                    }
                    break;
                case PrincipalScreenChoices.RegisterNewUser:
                    Console.Clear();
                    UserService.PrintAddUser();
                    Thread.Sleep(1500);
                    Console.Clear();
                    while (true) 
                    {
                        if (!_LoginScreen())
                        {
                            break;
                        }
                    }
                    break;
                case PrincipalScreenChoices.Exit:
                    return;
                default:
                    StringExtensions.Error("Invalid option! Please select 1-3.");
                    Thread.Sleep(1500);
                    break;
            }
        }

        private static void _PerformTasksScreen(TasksScreenChoices choice)
        {
            switch (choice)
            {
                case TasksScreenChoices.ShowAllTasks:
                    Console.Clear();
                    MissionService.PrintMissionByUserId();
                    break;

                case TasksScreenChoices.AddNewTask:
                    Console.Clear();
                    MissionService.PrintAddMission();
                    break;

                case TasksScreenChoices.DeleteTask:
                    Console.Clear();
                    MissionService.PrintRemoveMission();
                    break;

                case TasksScreenChoices.UpdateTask:
                    Console.Clear();
                    ShowUpdateTasksMenu();
                    break;

                case TasksScreenChoices.MarkTaskAsCompleted:
                    Console.Clear();
                    MissionService.PrintCompletedMission();
                    break;

                case TasksScreenChoices.ShowCompletedTasks:
                    Console.Clear();
                    MissionService.PrintMissionListIsCompleted();
                    break;

                case TasksScreenChoices.ShowPendingTasks:
                    Console.Clear();
                    MissionService.PrintMissionListIsNotCompleted();
                    break;

                case TasksScreenChoices.UserManagement:
                    Console.Clear();
                    ShowUserManagerScreen();
                    break;

                case TasksScreenChoices.Exit:
                    Console.Clear();
                    ShowPrincipalScreen();
                    return;

                default:
                    StringExtensions.Error("Invalid option! Please select 1-9.");
                    Thread.Sleep(1500);
                    break;
            }


            // إعادة عرض القائمة بعد تنفيذ كل عملية (ماعدا الخروج)
            if (choice != TasksScreenChoices.Exit && StringExtensions.ConfirmReturnToMenu())
            {
                ShowTasksMenu();
            }
        }

        private static void _PerformUpdateTasksScreen(UpdateTaskScreenChoices choice)
        {
            switch (choice)
            {
                case UpdateTaskScreenChoices.All:
                    Console.Clear();
                    MissionService.PrintUpdateMission();
                    break;

                case UpdateTaskScreenChoices.UpdateDeadLine:
                    Console.Clear();
                    MissionService.PrintUpdateDeadLineMission();
                    break;

                case UpdateTaskScreenChoices.Exit:
                    Console.Clear();
                    ShowTasksMenu();
                    return;

                default:
                    StringExtensions.Error("Invalid option! Please select 1-3.");
                    Thread.Sleep(1500);
                    break;
            }


            // إعادة عرض القائمة بعد تنفيذ كل عملية (ماعدا الخروج)
            if (choice != UpdateTaskScreenChoices.Exit && StringExtensions.ConfirmReturnToMenu())
            {
                ShowUpdateTasksMenu();
            }
        }

        private static void _PerformUserManagerScreen(UserManagerScreenChoices choice)
        {
            switch (choice)
            {
                case UserManagerScreenChoices.DeleteUser:
                    Console.Clear();
                    UserService.PrintRemoveUser();
                    Thread.Sleep(1500);
                    Console.Clear();
                    ShowPrincipalScreen();
                    break;
                case UserManagerScreenChoices.UpdateUser:
                    Console.Clear();
                    ShowUserUpdateMenu();
                    break;
                case UserManagerScreenChoices.Exit:
                    Console.Clear();
                    ShowTasksMenu();
                    return;
                default:
                    StringExtensions.Error("Invalid option! Please select 1-3.");
                    Thread.Sleep(1500);
                    break;
            }

            // إعادة عرض القائمة بعد تنفيذ كل عملية (ماعدا الخروج)
            if (choice != UserManagerScreenChoices.Exit && StringExtensions.ConfirmReturnToMenu())
            {
                ShowUserManagerScreen();
            }
        }

        private static void _PerformUserUpdateScreen(UserUpdateScreenChoices choice)
        {

            switch (choice)
            {
                case UserUpdateScreenChoices.UpdateUserName:
                    Console.Clear();
                    UserService.PrintUpdateUserNameUser();
                    break;
                case UserUpdateScreenChoices.UpdateEmail:
                    Console.Clear();
                    UserService.PrintUpdateEmailUser();
                    break;
                case UserUpdateScreenChoices.UpdatePhone:
                    Console.Clear();
                    UserService.PrintUpdatePhoneUser();
                    break;
                case UserUpdateScreenChoices.UpdatePassword:
                    Console.Clear();
                    UserService.PrintUpdatePasswordUser();
                    break;
                case UserUpdateScreenChoices.Exit:
                    Console.Clear();
                    ShowUserManagerScreen();
                    return;
                default:
                    StringExtensions.Error("Invalid option! Please select 1-5.");
                    Thread.Sleep(1500);
                    break;
            }

            // إعادة عرض القائمة بعد تنفيذ كل عملية (ماعدا الخروج)
            if (choice != UserUpdateScreenChoices.Exit && StringExtensions.ConfirmReturnToMenu())
            {
                ShowUserUpdateMenu();
            }
        }

        private static void ShowTasksMenu()
        {
            Console.Clear();
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Task Manager Menu  ", ConsoleColor.DarkMagenta);

            Console.WriteLine("\t\t\t\t\t     ╔══════════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t     ║   [1] Show All Tasks                             ║");
            Console.WriteLine("\t\t\t\t\t     ║   [2] Add New Task                               ║");
            Console.WriteLine("\t\t\t\t\t     ║   [3] Delete Task                                ║");
            Console.WriteLine("\t\t\t\t\t     ║   [4] Update Task                                ║");
            Console.WriteLine("\t\t\t\t\t     ║   [5] Mark Task as Completed                     ║");
            Console.WriteLine("\t\t\t\t\t     ║   [6] Show Completed Tasks                       ║");
            Console.WriteLine("\t\t\t\t\t     ║   [7] Show Pending Tasks                         ║");
            Console.WriteLine("\t\t\t\t\t     ║   [8] User Management                            ║");
            Console.WriteLine("\t\t\t\t\t     ║   [9] Exit                                       ║");
            Console.WriteLine("\t\t\t\t\t     ╚══════════════════════════════════════════════════╝");

            int Choice = StringExtensions.ReadIntNumberBetween(1, 9, "\t\t\t\t\t     Choose what do you want to do? [1 to 9]? ", "\tPlese Enter Your Choice [1 To 9]: ");

            _PerformTasksScreen((TasksScreenChoices)Choice);
        }

        private static void ShowUpdateTasksMenu()
        {
            Console.Clear();
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("       Update Task Menu  ", ConsoleColor.DarkMagenta);
            Console.WriteLine("\t\t\t\t\t     ╔══════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t     ║   [1] Update All Task                        ║");
            Console.WriteLine("\t\t\t\t\t     ║   [2] Update Task DeadLine                   ║");
            Console.WriteLine("\t\t\t\t\t     ║   [3] Exit                                   ║");
            Console.WriteLine("\t\t\t\t\t     ╚══════════════════════════════════════════════╝");
            int Choice = StringExtensions.ReadIntNumberBetween(1, 3, "\t\t\t\t\t     Choose what do you want to do? [1 to 3]? ", "\tPlese Enter Your Choice [1 To 3]: ");
            _PerformUpdateTasksScreen((UpdateTaskScreenChoices)Choice);
        }

        private static void ShowUserManagerScreen()
        {
            Console.Clear();
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("       User Manager Menu   ", ConsoleColor.DarkMagenta);
            Console.WriteLine("\t\t\t\t\t     ╔══════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t     ║   [1] Delete User                            ║");
            Console.WriteLine("\t\t\t\t\t     ║   [2] Update User                            ║");
            Console.WriteLine("\t\t\t\t\t     ║   [3] Exit                                   ║");
            Console.WriteLine("\t\t\t\t\t     ╚══════════════════════════════════════════════╝");
            int Choice = StringExtensions.ReadIntNumberBetween(1, 3, "\t\t\t\t\t     Choose what do you want to do? [1 to 3]? ", "\tPlese Enter Your Choice [1 To 3]: ");
            _PerformUserManagerScreen((UserManagerScreenChoices)Choice);
        }

        private static void ShowUserUpdateMenu()
        {
            Console.Clear();
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("       User Update Menu    ", ConsoleColor.DarkMagenta);
            Console.WriteLine("\t\t\t\t\t     ╔══════════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t     ║   [1] Update User Name                       ║");
            Console.WriteLine("\t\t\t\t\t     ║   [2] Update Email                           ║");
            Console.WriteLine("\t\t\t\t\t     ║   [3] Update Phone                           ║");
            Console.WriteLine("\t\t\t\t\t     ║   [4] Update Password                        ║");
            Console.WriteLine("\t\t\t\t\t     ║   [5] Exit                                   ║");
            Console.WriteLine("\t\t\t\t\t     ╚══════════════════════════════════════════════╝");
            int Choice = StringExtensions.ReadIntNumberBetween(1, 5, "\t\t\t\t\t     Choose what do you want to do? [1 to 5]? ", "\tPlese Enter Your Choice [1 To 5]: ");
            _PerformUserUpdateScreen((UserUpdateScreenChoices)Choice);
        }

        public static void ShowPrincipalScreen()
        {
            Console.Clear();
            //Console.WriteLine("Welcome to Todoo List Application\n\n");
            StringExtensions.PrintCenteredBox("  WELCOME TO TASK MANAGER  ", ConsoleColor.DarkMagenta);

            Console.WriteLine("\t\t\t\t\t\t   ╔══════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t\t   ║   [1] Login                          ║");
            Console.WriteLine("\t\t\t\t\t\t   ║   [2] Register New User              ║");
            Console.WriteLine("\t\t\t\t\t\t   ║   [3] Exit                           ║");
            Console.WriteLine("\t\t\t\t\t\t   ╚══════════════════════════════════════╝");

            int Choice = StringExtensions.ReadIntNumberBetween(1, 3, "\t\t\t\t\t\t   Choose what do you want to do? [1 to 3]? ", "\tPlese Enter Your Choice [1 To 3]: ");

            _PerformPrincipalScreen((PrincipalScreenChoices)Choice);
        }
    }
}
