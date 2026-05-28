namespace los_empire
{
    using Models;
    using Services;

    internal class Program
    {
        static void Main(string[] args)
        {
            var service = new AppointmentService();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Clinic Appointment Scheduler");
                Console.WriteLine("1) Schedule appointment");
                Console.WriteLine("2) Immediate (walk-in) appointment");
                Console.WriteLine("3) List appointments");
                Console.WriteLine("4) Exit");
                Console.Write("Select an option: ");
                var opt = Console.ReadLine();

                if (opt == "1")
                {
                    Console.Write("Patient name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    Console.Write("Date and time (yyyy-MM-dd HH:mm): ");
                    var dtStr = Console.ReadLine();
                    if (DateTime.TryParseExact(dtStr, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out var dt))
                    {
                        if (!service.IsSlotAvailable(dt))
                        {
                            Console.WriteLine("The selected slot is not available.");
                        }
                        else
                        {
                            var appt = service.Schedule(name, dt);
                            Console.WriteLine($"Scheduled: {appt}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid date/time format.");
                    }
                }
                else if (opt == "2")
                {
                    Console.Write("Patient name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    var appt = service.ScheduleImmediate(name);
                    Console.WriteLine($"Immediate appointment created: {appt}");
                }
                else if (opt == "3")
                {
                    Console.WriteLine("Appointments:");
                    foreach (var a in service.GetAll())
                    {
                        Console.WriteLine(a);
                    }
                }
                else if (opt == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown option.");
                }
            }
        }
    }
}
