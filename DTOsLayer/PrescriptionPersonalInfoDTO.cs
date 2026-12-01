using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DTOsLayer
{
    public class PrescriptionPersonalInfoDTO
    {
        public int PrescriptionID { get; set; }
        public string PatientName { get; set; }
        public string DoctorName { get; set; }

        // DB allows null, but using DateTime struct.
        public DateTime IssueDate { get; set; }

        public string Description { get; set; }

        
        public string Weight { get; set; }
        public string Height { get; set; }
        public string Pulse { get; set; }
        public string Temperature { get; set; }

        public string BloodPressure { get; set; }
        
        public PrescriptionPersonalInfoDTO()
        {
            PatientName = string.Empty;
            DoctorName = string.Empty;
            Description = string.Empty;
            Weight = string.Empty;
            Height = string.Empty;
            Pulse = string.Empty;
            Temperature = string.Empty;
            BloodPressure = string.Empty;
            
        }

        
        public PrescriptionPersonalInfoDTO(int prescriptionID, string patientName, string doctorName,
                                           DateTime issueDate, string description, string weight,
                                           string height, string pulse, string temperature, string bloodPressure)
        {
            PrescriptionID = prescriptionID;
            PatientName = patientName;
            DoctorName = doctorName;
            IssueDate = issueDate;
            Description = description;
            Weight = weight;
            Height = height;
            Pulse = pulse;
            Temperature = temperature;
            BloodPressure = bloodPressure;
            
        }
    }
}
