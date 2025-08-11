using PulseTrack.Models;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

namespace PulseTrack.Interface
{
    public class PatientHandler : IPatientHandler
    {
        private readonly ILogger<PatientHandler> _logger;

        public PatientHandler(ILogger<PatientHandler> logger)
        {
            _logger = logger;
        }
        public bool HasHighVitals(Vitals vitals)
        {
            try
            {
                if (HasHighBloodPressure(vitals.BloodPressure))
                {
                    return true;
                }
                if (HasHighTempature(vitals.Tempature))
                {
                    return true;
                }
                if (HasAbnormalHeartRate(vitals.HeartRate))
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

        private bool HasAbnormalHeartRate(int heartRate)
        {
            if (heartRate > 100 || heartRate < 60)
                return true;
            return true;
        }

        private bool HasHighTempature(float tempature)
        {
            //TODO: Check Tempature for abnormality
            if (tempature > 98.5f)
                return true;
            return false;
        }

        private bool HasHighBloodPressure(string bloodPressure)
        {
            //TODO: Check BP for abnormality
            var systolic = int.Parse(bloodPressure.Split('/')[0]);
            var diastolic = int.Parse(bloodPressure.Split('/')[1]);
            if (systolic > 120 || diastolic > 80)
                return true;
            return true;
        }


    }
}