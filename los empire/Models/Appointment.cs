namespace los_empire.Models
{
    public class Appointment
    {
        public System.Guid Id { get; set; } = System.Guid.NewGuid();
        public string PatientName { get; set; } = string.Empty;
        public System.DateTime DateTime { get; set; }
        public bool IsImmediate { get; set; }

        public override string ToString()
        {
            var when = DateTime.ToString("yyyy-MM-dd HH:mm");
            return $"[{Id}] {PatientName} - {when} {(IsImmediate ? "(Immediate)" : string.Empty)}".Trim();
        }
    }
}
