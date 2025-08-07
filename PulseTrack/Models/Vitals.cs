namespace PulseTrack.Models
{
    public sealed class Vitals
    {
        public Guid PatientId { get; set; }
        public int HeartRate { get; set; }
        public string BloodPressure { get; set; }
        public float Tempature { get; set; }
    }

}
