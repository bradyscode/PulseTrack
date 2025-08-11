using PulseTrack.Models;

namespace PulseTrack.Interface
{
    public interface IPatientHandler
    {
        bool HasHighVitals(Vitals vitals);
    }
}
