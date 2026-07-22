using System;
using System.Collections;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Learning_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu.LoadTasks();
            Menu.StartMenu();
            Menu.SaveTasks();
        }

        static class Menu
        {
            private static List<Task> tasks = new List<Task>();
            public static void StartMenu()
            {
                bool isMenuRunning = true;

                while (isMenuRunning)
                {
                    ShowMenu();

                    Console.Write("\nChoose what you want to do: ");
                    if (int.TryParse(Console.ReadLine(), out int input) & input > 0 & input <= 7)
                    {
                        switch (input)
                        {
                            case 1:
                                {
                                    var result = EnterTask();

                                    if (result == null)
                                    {
                                        break;
                                    }

                                    var common = result.Value;

                                    Console.WriteLine("\nEnter reporter: ");
                                    string reporter = Console.ReadLine() ?? "";

                                    WorkTask workTask = new WorkTask(common.title, common.priority, common.deadline, reporter);
                                    tasks.Add(workTask);
                                    SaveTasks();
                                    break;
                                }
                            case 2:
                                {
                                    var result = EnterTask();

                                    if (result == null) 
                                    {
                                        break;
                                    }

                                    var common = result.Value;

                                    Console.WriteLine("\nEnter Category (Family, Finance, Hobby, Health, Other): ");
                                    var Input = Console.ReadLine();
                                    if (Enum.TryParse<Category>(Input, true, out Category category))
                                    {
                                        PersonalTask personalTask = new PersonalTask(common.title, common.priority, common.deadline, category);
                                        tasks.Add(personalTask);
                                    }
                                    else
                                    {
                                        ShowError();
                                    }

                                    SaveTasks();
                                    break;
                                }
                            case 3:
                                Console.Clear();
                                Console.WriteLine("Select: Which tasks would you like to see?");
                                Console.WriteLine("1 - All Task");
                                Console.WriteLine("2 - Only not completed task.");
                                Console.WriteLine("3 - Only completed task");
                                if (int.TryParse(Console.ReadLine(), out int number))
                                {
                                    switch (number)
                                    {
                                        case 1:
                                            for (int i = 0; i < tasks.Count; i++)
                                            {
                                                Console.WriteLine($"\nTask {i + 1}");
                                                tasks[i].ShowInfo();
                                            }
                                            break;
                                        case 2:
                                            for (int i = 0; i < tasks.Count; i++)
                                            {
                                                if (tasks[i].Completed == false)
                                                {
                                                    Console.WriteLine($"\nTask {i + 1}");
                                                    tasks[i].ShowInfo();
                                                }
                                            }
                                            break;
                                        case 3:
                                            for (int i = 0; i < tasks.Count; i++)
                                            {
                                                if (tasks[i].Completed == true)
                                                {
                                                    Console.WriteLine($"\nTask {i + 1}");
                                                    tasks[i].ShowInfo();
                                                }
                                            }
                                            break;
                                        }   
                                    }
                                break;
                            case 4:
                                Console.Clear();
                                Console.WriteLine("Select a priority: ");
                                string InputPriority = Console.ReadLine() ?? "";
                                if (Enum.TryParse<Priority>(InputPriority, true, out Priority priority))
                                {
                                    var TheRightPriority = tasks
                                        .Where(p => p.Priority == priority)
                                        .OrderBy(p => p.Priority);

                                    foreach (var task in TheRightPriority)
                                    {
                                        task.ShowInfo();
                                    }
                                }

                                break;
                            case 5:
                                Console.Clear();
                                for (int i = 0; i < tasks.Count; i++)
                                {
                                    Console.WriteLine($"\nTask {i + 1}");
                                    tasks[i].ShowInfo();
                                }

                                Console.Write("Select the task you have completed (1, 2, 3..): ");
                                if (int.TryParse(Console.ReadLine(), out int completedTask) && completedTask > 0 && completedTask <= tasks.Count)
                                    tasks[completedTask - 1].Completed = true;

                                else
                                    ShowError();
                                break;
                            case 6:
                                Console.Clear();
                                for (int i = 0; i < tasks.Count; i++)
                                {
                                    Console.WriteLine($"\nTask {i + 1}");
                                    tasks[i].ShowInfo();
                                }

                                Console.WriteLine("Select the task you want to delete: ");
                                if (int.TryParse(Console.ReadLine(), out int deleteTask) && deleteTask > 0 && deleteTask <= tasks.Count)
                                    tasks.RemoveAt(deleteTask - 1);

                                else
                                    ShowError();
                                break;
                            case 7:
                                Console.WriteLine("The program exited successfully.");
                                isMenuRunning = false;
                                break;
                        }
                    }
                    else
                    {
                        ShowError();
                    }
                }
            }
            public static void ShowMenu()
            {
                Console.WriteLine("\n=== Task Manager ===");
                Console.WriteLine("1. Add a work task");
                Console.WriteLine("2. Add a personal task");
                Console.WriteLine("3. Show all tasks");
                Console.WriteLine("4. Show tasks by priority");
                Console.WriteLine("5. Complete the task");
                Console.WriteLine("6. Delete Task");
                Console.WriteLine("7. Exit");
            }

            public static void ShowError()
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You entered an incorrect value.\n");
                Console.ResetColor();
            }

            public static (string title, Priority priority, DueDate deadline)? EnterTask()
            {
                Console.Write("\nEnter Title: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("\nEnter Priority (low, medium, high): ");
                string Input = Console.ReadLine() ?? "";

                if (Enum.TryParse<Priority>(Input, true, out Priority priority))
                {
                    Console.Write("\nEnter Deadline (Day, Month, Year): ");
                    Input = Console.ReadLine() ?? "";
                    string[] parts = Input.Split(' ');

                    if (int.TryParse(parts[0], out int day) && int.TryParse(parts[1], out int month) && int.TryParse(parts[2], out int year))
                    {
                        DueDate deadline = new DueDate(day, month, year);

                        return (title, priority, deadline);
                    }
                    else
                    {
                        ShowError();
                        return null;
                    }
                }
                else
                {
                    ShowError();
                    return null;
                }
            }
            
            public static void SaveTasks()
            {
                string jsonTasks = JsonSerializer.Serialize(tasks);

                File.WriteAllText("Tasks.json", jsonTasks);
            }

            public static void LoadTasks()
            {
                if (File.Exists("Tasks.json"))
                {
                    string loadedJson = File.ReadAllText("Tasks.json");
                    tasks = JsonSerializer.Deserialize<List<Task>>(loadedJson);
                }
            }
        }

        enum Priority
        {
            low,
            medium,
            high
        }

        enum Category
        {
            Family,
            Finance,
            Hobby,
            Health,
            Other
        }

        struct DueDate
        {
            public int Year { get; set; }
            public int Month { get; set; }
            public int Day { get; set; }

            public DueDate(int day, int month, int year)
            {
                Day = day; Month = month; Year = year;
            }

            public override string ToString() => $"{Day}.{Month}.{Year}";
        }

        [JsonDerivedType(typeof(WorkTask), typeDiscriminator: "work")]
        [JsonDerivedType(typeof(PersonalTask), typeDiscriminator: "personal")]
        abstract class Task
        {
            public string Title { get; set; }
            public Priority Priority { get; set; }
            public DueDate Deadline { get; set; }

            public bool Completed { get; set; } = false;
            public Task(string title, Priority priority, DueDate deadline)
            {
                Title = title;
                Priority = priority;
                Deadline = deadline;
            }

            public virtual void ShowInfo()
            {
                Console.WriteLine($"\nTitle: {Title}\nPriority: {Priority}\nDeadline: {Deadline}\nStatus: {(Completed ? "Completed" : "Not Completed")}");
            }
        }

        class WorkTask : Task
        {
            public string Reporter { get; set; }
            public WorkTask (string title, Priority priority, DueDate deadline, string reporter) : base(title, priority, deadline)
            {
                Reporter = reporter;
            }
            public override void ShowInfo()
            {
                base.ShowInfo();
                Console.WriteLine($"\nReporter: {Reporter}");
            }
        }

        class PersonalTask : Task
        {
            public Category Category { get; set; }
            public PersonalTask(string title, Priority priority, DueDate deadline, Category category) : base(title, priority, deadline) 
            {
                Category = category;
            }

            public override void ShowInfo()
            {
                base.ShowInfo();
                Console.WriteLine($"\nCategory: {Category}");
            }
        }
    }
}