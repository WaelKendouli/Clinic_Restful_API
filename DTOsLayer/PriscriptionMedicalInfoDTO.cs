using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOsLayer
{
    public class PriscriptionMedicalInfoDTO
    {
        public int PrescriptionID { get; set; }

        // DB allows null, mapped to string to hold nulls without '?' 
        public string MedicationID { get; set; }
        public string Dosage { get; set; }
        public string Frequancy { get; set; } // Kept the spelling from your image header

        // DB allows null dates, mapped to string to hold nulls without '?' 
        public string StartDate { get; set; }
        public string EndDate { get; set; }

        // DB allows null ID, mapped to string to hold nulls without '?' 
        public string ID { get; set; }

        public string MedicationName { get; set; }
        public string Strength { get; set; }
        public string CategoryName { get; set; }
        public string FormName { get; set; }

        // Parameterless constructor
        public PriscriptionMedicalInfoDTO()
        {
            MedicationID = string.Empty;
            Dosage = string.Empty;
            Frequancy = string.Empty;
            StartDate = string.Empty;
            EndDate = string.Empty;
            ID = string.Empty;
            MedicationName = string.Empty;
            Strength = string.Empty;
            CategoryName = string.Empty;
            FormName = string.Empty;
        }

        // Parameterized constructor
        public PriscriptionMedicalInfoDTO(
            int prescriptionID,
            string medicationID,
            string dosage,
            string frequancy,
            string startDate,
            string endDate,
            string id,
            string medicationName,
            string strength,
            string categoryName,
            string formName)
        {
            PrescriptionID = prescriptionID;
            MedicationID = medicationID;
            Dosage = dosage;
            Frequancy = frequancy;
            StartDate = startDate;
            EndDate = endDate;
            ID = id;
            MedicationName = medicationName;
            Strength = strength;
            CategoryName = categoryName;
            FormName = formName;
        }
    }
}
