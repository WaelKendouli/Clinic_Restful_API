using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DTOsLayer;
using ClinicLogicLayer;
namespace ClinicManagementSystemAPI.Controllers
{
    [Route("api/Doctors")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
//<<<<<<< HEAD
        [HttpPost("AddNewDoctor" , Name = "AddNewDoctor")]
        public async Task<IActionResult> PostDoctor([FromBody] DoctorDTO DTO)
        {
           /* clsDoctor NewDoctor = new clsDoctor(DTO.FirstName, DTO.LastName, DTO.DateOfBirth, DTO.Phone, DTO.Email,
                DTO.Address, DTO.Gender,
                DTO.PhotoURL, DTO.SpecializationID);
            if (!await NewDoctor.Save())
            {
                return BadRequest("New Doctor was not added");
            }*/
            return Ok(DTO);
        }


        [HttpGet("GetSpecializations", Name = "GetSpecializations")]
        public async Task<IActionResult> GetSepcializations()
        {
            Dictionary<string, int> specializations = await clsDoctor.GetSpecializations();
            if (specializations == null)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok(specializations);
        }

        [HttpGet("GetAllDoctors", Name = "GetAllDoctors")]
        public async Task<IActionResult> GetDoctors()
        {
            List<DoctorDTO> liDoctors = await clsDoctor.ShowListOfDoctorsAsListAsync();
            if (liDoctors == null)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok(liDoctors);
        }

        [HttpPut("UpdateDoctor/{id}", Name = "UpdateDoctor")]
        public async Task<IActionResult> UpdateDoctor([FromBody] DoctorDTO DTO)
        {
            return Ok("Doctor updated successfully");
            /* if(await clsDoctor.UpdateDoctorAsync(DTO.DoctorID, DTO.FirstName, DTO.LastName, DTO.DateOfBirth, DTO.Phone, DTO.Email, DTO.Address, DTO.Gender, DTO.PhotoURL, DTO.SpecializationID))
             {
                 return Ok("Doctor updated successfully");
             }
             else
             {
                 return BadRequest("Doctor wasn't updated"); 
             }*/
        }
        [HttpGet("GetDoctorsListForOptions", Name = "GetDoctorsListForOptions")]
        public async Task<IActionResult> GetDoctorsListForOptions()
        {
            Dictionary<string, int> doctors = await clsDoctor.GetDoctorsListForOptionsAsync();
            if (doctors == null)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok(doctors);
        }
        [HttpGet("GetListOfAppointmentsByDoctorID/{DoctorId}", Name = "GetListOfAppointmentsByDoctorID")]
        public async Task<IActionResult> GetListOfAppointmentsByDoctorID(int DoctorId)
        {
            List<us_AppointmentItemDTO> appointments = await clsDoctor.GetListOfAppointmentsByDoctorIDAsync(DoctorId);
            if (appointments == null)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok(appointments);
        }
        
        [HttpGet("GetListOfScheduelByDoctorID/{DoctorId}", Name = "GetListOfScheduelByDoctorID")]
        public async Task<IActionResult> GetListOfScheduelByDoctorID(int DoctorId)
        {
            var Scheduels = await clsDoctor.GetDoctorScheduleAsync(DoctorId);
            if (Scheduels == null)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok(Scheduels);
        }

        [HttpPost("RequestEditingScheduel", Name = "RequestEditingScheduel")]
        public async Task<IActionResult> RequestEditingScheduel([FromBody]RequestedEditScheduleDTO dto)
        {
            int ReqID = await clsDoctor.AddNewScheduleRequestAsync(dto);
            if (ReqID < 0)
            {
                return BadRequest("Bad request from the client side");
            }
            return Ok("Request was added successfully");
        }
    }
}
