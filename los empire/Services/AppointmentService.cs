namespace los_empire.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using Models;

    public class AppointmentService
    {
        private readonly List<Appointment> _appointments = new();

        public Appointment Schedule(string patientName, System.DateTime dateTime, bool isImmediate = false)
        {
            var appt = new Appointment
            {
                PatientName = patientName,
                DateTime = dateTime,
                IsImmediate = isImmediate
            };

            _appointments.Add(appt);
            return appt;
        }

        public Appointment ScheduleImmediate(string patientName)
        {
            return Schedule(patientName, System.DateTime.Now, true);
        }

        public IEnumerable<Appointment> GetAll()
        {
            return _appointments.OrderBy(a => a.DateTime).ToList();
        }

        public bool IsSlotAvailable(System.DateTime dateTime)
        {
            // Very simple check: disallow exact same minute
            return !_appointments.Any(a => a.DateTime.Year == dateTime.Year
                                           && a.DateTime.Month == dateTime.Month
                                           && a.DateTime.Day == dateTime.Day
                                           && a.DateTime.Hour == dateTime.Hour
                                           && a.DateTime.Minute == dateTime.Minute);
        }
    }
}
