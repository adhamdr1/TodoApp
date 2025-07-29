

using System.Data;
using Todoo_List.Data;
using Todoo_List.Entities;

namespace Todoo_List.Helper
{
    public partial class MissionService
    {
        private static string confirmation = "";

        private static void _AddMission(string title, string description, DateTime deadline, bool isCompleted = false, DateTime? finishedAt = null)
        {
            using (var context = new AppDbContext())
            {
                if (!context.Users.Any(u => u.Id == UserSession.CurrentUserId))
                {
                    StringExtensions.Error($"User with ID '{UserSession.CurrentUserId}' not found, Cannot add mission");
                    return;
                }


                var mission = new Mission
                {
                    Title = title,
                    Description = description,
                    IsCompleted = isCompleted,
                    CreatedAt = DateTime.Now,
                    Deadline = deadline,
                    FinishedAt = isCompleted ? finishedAt ?? DateTime.Now : null,
                    UserId = UserSession.CurrentUserId
                };

                context.Missions.Add(mission);


                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);
                StringExtensions.MissionDetails(mission, user);


                confirmation = StringExtensions.Confirmation("Do you want to save this mission? (y/n): ");

                if (confirmation == "y")
                {
                    context.SaveChanges();
                    StringExtensions.Successfull($"Mission '{mission.Id}' added successfully.");
                }
                else
                {
                    StringExtensions.Error($"Mission '{mission.Title}' addition cancelled");
                }
            }
        }
        private static void _RemoveMission(int MissionId)
        {
            using (var context = new AppDbContext())
            {
                var mission = context.Missions.FirstOrDefault(u => u.Id == MissionId);

                context.Missions.Remove(mission);

                confirmation = StringExtensions.Confirmation("Do you want to Remove this mission? (y/n): ");

                if (confirmation == "y")
                {
                    context.SaveChanges();

                    StringExtensions.Successfull($"Mission '{mission.Id}' Removed successfully :)");

                }
                else
                {
                    StringExtensions.Error($"Mission '{mission.Id}' Removing cancelled");
                }

            }

        }
        private static void _UpdateDeadLineMission(int MissionId)
        {
            using (var context = new AppDbContext())
            {
                var mission = context.Missions.FirstOrDefault(u => u.Id == MissionId);

                DateTime deadline = StringExtensions.ReadDateTime("Enter New Deadline (yyyy-MM-dd): ");

                var confirmation = StringExtensions.Confirmation("Do you want to Update Deadline Mission this User? (y/n): ");

                if (confirmation == "y")
                {
                    mission.Deadline = deadline;
                    mission.MarkAsNotCompleted();
                    context.SaveChanges();
                    StringExtensions.Successfull($"Deadline For Mission '{mission.Title}' Updated Successfully");
                }
                else
                {
                    StringExtensions.Error($"Deadline For Mission '{mission.Title}' Updated Cancelled");
                }
            }
        }
        private static void _UpdateMission(int MissionId)
        {
            using (var context = new AppDbContext())
            {
                var mission = context.Missions.FirstOrDefault(u => u.Id == MissionId);

                string title = StringExtensions.ReadString("Enter New Title: ");
                string description = StringExtensions.ReadString("Enter New Description: ");
                DateTime deadline = StringExtensions.ReadDateTime("Enter New Deadline (yyyy-MM-dd): ");

                var confirmation = StringExtensions.Confirmation("Do you want to Update Mission this User? (y/n): ");

                if (confirmation == "y")
                {
                    mission.Title = title;
                    mission.Description = description;
                    mission.Deadline = deadline;
                    mission.MarkAsNotCompleted();
                    context.SaveChanges();
                    StringExtensions.Successfull($"Mission For '{mission.Id}' Updated Successfully");
                }
                else
                {
                    StringExtensions.Error($"Mission For '{mission.Id}' Updated Cancelled");
                }
            }
        }

        private static void _CompletedMission(int MissionId)
        {
            using (var context = new AppDbContext())
            {
                var mission = context.Missions.FirstOrDefault(u => u.Id == MissionId);


                if (mission.IsCompleted)
                {
                    StringExtensions.Error($"Mission '{mission.Title}' is already completed.");
                    return;
                }

                var confirmation = StringExtensions.Confirmation("Do you want to Completed Mission this User? (y/n): ");

                if (confirmation == "y")
                {
                    mission.MarkAsCompleted();

                    context.SaveChanges();

                    StringExtensions.Successfull($"Mission For '{mission.Title}' Is Completed");
                }
                else
                {
                    StringExtensions.Error($"Mission For '{mission.Title}' For User '{mission.User.FullName}' Is Not Completed");
                }
            }
        }

        private static bool _GetMissionById()
        {
            using (var context = new AppDbContext())
            {
                var user = context.Users.FirstOrDefault(u => u.Id == UserSession.CurrentUserId);

                if (user == null)
                {
                    StringExtensions.Error($"User for '{UserSession.CurrentUserId}' not found.");
                    return false;
                }
                else
                {
                    var missions = context.Missions.Where(u => u.UserId == UserSession.CurrentUserId).ToList();

                    if (!missions.Any())
                    {
                        StringExtensions.Error($"No Missions For User Id '{UserSession.CurrentUserId}' in Application");
                        return false; 
                    }

                    Console.ForegroundColor = ConsoleColor.DarkCyan;


                    Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine($"║{user.UserName.PadLeft(44).PadRight(84)}  ║");
                    Console.WriteLine("╠════════╤══════════════════════╤═════════════════════════════════════╤════════════════╣");
                    Console.WriteLine("║   ID   │ Title                │ Description                         │ Deadline       ║");
                    Console.WriteLine("╠════════╪══════════════════════╪═════════════════════════════════════╪════════════════╣");


                    foreach (var m in missions)
                    {
                        Console.Write($"║ {m.Id.ToString().PadRight(6)} │ ");
                        Console.Write($"{m.Title.Truncate(18).PadRight(20)} │ ");
                        Console.Write($"{m.Description.Truncate(30).PadRight(35)} │ ");
                        Console.WriteLine($"{m.Deadline:yyyy-MM-dd}     ║");
                    }


                    Console.WriteLine("╚════════╧══════════════════════╧═════════════════════════════════════╧════════════════╝");
                    Console.ResetColor();

                    return true;
                }
            }
        }

        private static void _GetMissionList()
        {
            using (var context = new AppDbContext())
            {
                var missions = context.Missions.ToList();

                if (!missions.Any())
                {
                    StringExtensions.Error($"No missions in Application");
                    return;
                }

                Console.ForegroundColor = ConsoleColor.DarkCyan;


                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║{"MISSION LIST".PadLeft(55).PadRight(98)}║");
                Console.WriteLine("╠════════╤══════════════════════════╤══════════════════════════════════╤══════════════════╤════════╣");
                Console.WriteLine("║   ID   │         Title            │          Description             │   IsCompleted    │ UserID ║");
                Console.WriteLine("╠════════╪══════════════════════════╪══════════════════════════════════╪══════════════════╪════════╣");


                foreach (var m in missions)
                {
                    Console.Write($"║ {m.Id.ToString().PadRight(6)} │ ");
                    Console.Write($"{m.Title.Truncate(20).PadRight(22)}   │ ");
                    Console.Write($"{m.Description.Truncate(30).PadRight(33)}│ ");

                    Console.ForegroundColor = m.IsCompleted ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.Write($"{(m.IsCompleted ? "    Completed  " : "  Not Completed").PadRight(8)}  ");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;

                    Console.WriteLine($"│ {m.UserId.ToString().PadRight(6)} ║");
                }


                Console.WriteLine("╚════════╧══════════════════════════╧══════════════════════════════════╧══════════════════╧════════╝");
                Console.ResetColor();
            }

        }

        private static bool _GetMissionListIsCompleted()
        {
            using (var context = new AppDbContext())
            {
                var missions = context.Missions.Where(m =>(m.UserId== UserSession.CurrentUserId && m.IsCompleted == true)).ToList();

                if (!missions.Any())
                {
                    StringExtensions.Error($"No Missions Completed in Application ");
                    return false;
                }

                Console.ForegroundColor = ConsoleColor.DarkCyan;

                // Header
                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║{"MISSION LIST".PadLeft(55).PadRight(98)}║");
                Console.WriteLine("╠════════╤══════════════════════════╤══════════════════════════════════╤══════════════════╤════════╣");
                Console.WriteLine("║   ID   │         Title            │          Description             │   IsCompleted    │ UserID ║");
                Console.WriteLine("╠════════╪══════════════════════════╪══════════════════════════════════╪══════════════════╪════════╣");

                // Data Rows
                foreach (var m in missions)
                {
                    Console.Write($"║ {m.Id.ToString().PadRight(6)} │ ");
                    Console.Write($"{m.Title.Truncate(20).PadRight(22)}   │ ");
                    Console.Write($"{m.Description.Truncate(30).PadRight(33)}│ ");

                    Console.ForegroundColor = m.IsCompleted ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.Write($"{(m.IsCompleted ? "    Completed  " : "  Not Completed").PadRight(8)}  ");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;

                    Console.WriteLine($"│ {m.UserId.ToString().PadRight(6)} ║");
                }

                // Footer
                Console.WriteLine("╚════════╧══════════════════════════╧══════════════════════════════════╧══════════════════╧════════╝");
                Console.ResetColor();
                return true;
            }
        }

        private static bool _GetMissionListIsNotCompleted()
        {
            using (var context = new AppDbContext())
            {
                var missions = context.Missions.Where(m => (m.UserId == UserSession.CurrentUserId && m.IsCompleted == false)).ToList();

                if (!missions.Any())
                {
                    StringExtensions.Error($"No Missions Not Completed in Application");
                    return false;
                }

                Console.ForegroundColor = ConsoleColor.DarkCyan;


                Console.WriteLine("╔══════════════════════════════════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine($"║{"MISSION LIST".PadLeft(55).PadRight(98)}║");
                Console.WriteLine("╠════════╤══════════════════════════╤══════════════════════════════════╤══════════════════╤════════╣");
                Console.WriteLine("║   ID   │         Title            │          Description             │   IsCompleted    │ UserID ║");
                Console.WriteLine("╠════════╪══════════════════════════╪══════════════════════════════════╪══════════════════╪════════╣");


                foreach (var m in missions)
                {
                    Console.Write($"║ {m.Id.ToString().PadRight(6)} │ ");
                    Console.Write($"{m.Title.Truncate(20).PadRight(22)}   │ ");
                    Console.Write($"{m.Description.Truncate(30).PadRight(33)}│ ");

                    Console.ForegroundColor = m.IsCompleted ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.Write($"{(m.IsCompleted ? "    Completed  " : "  Not Completed").PadRight(8)}  ");
                    Console.ForegroundColor = ConsoleColor.DarkCyan;

                    Console.WriteLine($"│ {m.UserId.ToString().PadRight(6)} ║");
                }


                Console.WriteLine("╚════════╧══════════════════════════╧══════════════════════════════════╧══════════════════╧════════╝");
                Console.ResetColor();
                return true;
            }
        }

        //========================================================== 

        public static void PrintAddMission()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        ADD NEW MISSION    ", ConsoleColor.DarkMagenta);

            var (title, description, deadline) = StringExtensions.ReadMissionInfo();

            _AddMission(title, description, deadline, false);
        }

        public static void PrintRemoveMission()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Remove Mission     ", ConsoleColor.DarkMagenta);
            
            if(_GetMissionById())
            {
                int missionId = StringExtensions.ReadInt("Enter Mission ID              : ");

                _RemoveMission(missionId);
            }

            //_GetMissionById(userId);
        }

        public static void PrintMissionByUserId()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Mission By Id      ", ConsoleColor.DarkMagenta);
            _GetMissionById();
        }

        public static void PrintMissionList()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("         Mission List      ", ConsoleColor.DarkMagenta);

            _GetMissionList();
        }

        public static void PrintMissionListIsNotCompleted()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("Mission List IsNotCompleted", ConsoleColor.DarkMagenta);

            _GetMissionListIsNotCompleted();
        }

        public static void PrintMissionListIsCompleted()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("   Mission List IsCompleted", ConsoleColor.DarkMagenta);
            _GetMissionListIsCompleted();
        }

        public static void PrintUpdateMission()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Update Mission     ", ConsoleColor.DarkMagenta);
            if (_GetMissionById())
            {
                int missionId = StringExtensions.ReadInt("Enter Mission ID              : ");

                _UpdateMission(missionId);
            }
            
        }

        public static void PrintUpdateDeadLineMission()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("     Update DeadLine Mission", ConsoleColor.DarkMagenta);
            if (_GetMissionById())
            {
                int missionId = StringExtensions.ReadInt("Enter Mission ID              : ");

                _UpdateDeadLineMission(missionId);
            }
            
        }

        public static void PrintCompletedMission()
        {
            StringExtensions.PrintCenteredBoxWithCurrentUserAndDateNow("        Completed Mission  ", ConsoleColor.DarkMagenta);
            if(_GetMissionListIsNotCompleted())
            {
                int missionId = StringExtensions.ReadInt("Enter Mission ID              : ");
                _CompletedMission(missionId);
            }
        }
    }
}
