using PulseTrack.Models;

namespace PulseTrack.Interface
{
    public interface IAlertHandler
    {
        Task HandleAlertAsync(Vitals patientInformation);
    }
}
