using DTOsLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsLayer
{
    public class PrescriptionDTO : IF_GeneratableDTO
    {
        public int PrescriptionID { get; set; }
        public int MedicalRecordID { get; set; }

        public DateTime IssueDate { get; set; }
        public List<DescribedMedicationDTO> liMedications { get; set; } = new List<DescribedMedicationDTO>(); 
        

        public PrescriptionDTO(int prescriptionID, int medicalRecordID , List<DescribedMedicationDTO> Medications)
        {
            PrescriptionID = prescriptionID;
            MedicalRecordID = medicalRecordID;
            IssueDate = DateTime.Now;
            liMedications = Medications;
        }
       
        public PrescriptionDTO()
        {
        }
    }
}
