using DataAccessLayer;
using DTOsLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ClinicLogicLayer
{
    public class clsPrescriptionDataContainer
    {
        int _PescriptionID { get; set; } = -1;
        public PrescriptionPersonalInfoDTO PersonalData { get; set; } = new PrescriptionPersonalInfoDTO();
        public List<PriscriptionMedicalInfoDTO> liMedications { get; set; } = new List<PriscriptionMedicalInfoDTO>();

        public  clsPrescriptionDataContainer(int PrescriptionID)
        {
            this._PescriptionID = PrescriptionID;
        }

        public async void FetchData()
        {
            this.PersonalData = await clsPrescriptionDA.GetPersonalDataForPrintingPrescriptionAsync(this._PescriptionID);
            this.liMedications = await clsPrescriptionDA.GetPrescriptionMedicalInfoAsync(this._PescriptionID);
        }

    }
}
