using Microsoft.AspNetCore.Mvc;
using ClinicLogicLayer;
using DTOsLayer;
using ClinicLogicLayer.Utility;
namespace ClinicManagementSystemAPI.Controllers
{
    [Route("api/Prescription")]
    [ApiController]
    public class PrescriptionController : Controller
    {
        [HttpPost("AddNewPrescription" , Name ="AddNewPrescription")]
        public async Task<IActionResult> AddNewPrescription([FromBody] PrescriptionDTO prescriptionDTO)
        {
            
            var result = await clsPrescription.AddNewPrescriptionAsync(prescriptionDTO);

            if (result > 0)
            {
                return Ok(result);
            }

            return BadRequest("Prescription was adding failed");
        }

        [HttpPost("TurnPrescriptionToPdf_File/{PrescriptionID}", Name = "TurnPrescriptionToPdf_File")]
        public async Task<IActionResult> TurnToPDF(int PrescriptionID)
        {
            clsPrescriptionDataContainer Data = new clsPrescriptionDataContainer(PrescriptionID);
            await Data.FetchData();
            clsPrescriptionGenerator generator = new clsPrescriptionGenerator();
            var PDFResult = generator.Generate(Data);
            return File(PDFResult, "application/pdf", generator.FileName);
        }

    }
}
