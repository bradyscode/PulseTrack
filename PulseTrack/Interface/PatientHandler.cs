using PulseTrack.Models;

namespace PulseTrack.Interface
{
    public class PatientHandler : IPatientHandler
    {
        private ILogger<PatientHandler> _logger;

        public PatientHandler(ILogger<PatientHandler> logger) 
        {
            _logger = logger;
        }
        public bool HasHighVitals(Vitals vitals)
        {
			try
			{
                if(HasHighBloodPressure(vitals.BloodPressure))
                {
                    return true;
                }
                if(HasHighTempature(vitals.Tempature))
                {
                    return true;
                }
                if (HasHighHeartRate(vitals.HeartRate))
                {
                    return true;
                }
                return false;
			}
			catch (Exception ex)
			{
                _logger.LogError(ex.Message);
                return false;
			}
        }

        private bool HasHighHeartRate(int heartRate)
        {
            //TODO: Check Heart Rate for abnormality
            return true;
        }

        private bool HasHighTempature(float tempature)
        {
            //TODO: Check Tempature for abnormality
            return true;
        }

        private bool HasHighBloodPressure(string bloodPressure)
        {
            //TODO: Check BP for abnormality
            return true;
        }

        public Task SaveAlertAsync(Vitals patientInformation)
        {
            // TODO: Add your alert protocol here:
            // 1. Save alert to DB
            Console.WriteLine($"[ALERT LOGGED] Patient {patientInformation.PatientId} - Vitals out of range");
            return Task.CompletedTask;
        }
    }
}
