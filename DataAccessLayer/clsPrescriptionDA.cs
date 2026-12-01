using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTOsLayer;
using Microsoft.Data.SqlClient;
namespace DataAccessLayer
{
    public class clsPrescriptionDA
    {
        public static async Task<int> AddNewPrescriptionAsync(PrescriptionDTO dto)
        {
            if (dto.liMedications.Count == 0)
            {
                throw new Exception("a prescription should containt at least one medication");
            }
            try
            {
                var meds = new DataTable();
                meds.Columns.Add("MedicationID", typeof(int));
                meds.Columns.Add("Dosage", typeof(string));
                meds.Columns.Add("Frequncy", typeof(string));
                meds.Columns.Add("StartDate", typeof(DateTime));
                meds.Columns.Add("EndDate", typeof(DateTime));

                foreach (var m in dto.liMedications)
                {
                    meds.Rows.Add(
                        m.MedicationID,
                        m.Dosage,
                        m.Frequncy,
                        m.StartDate,
                        m.EndDate
                    );
                }
                using (SqlConnection conx = new SqlConnection(clsConnection.ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("SP_AddNewPrescription", conx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@MedicalRecordID", SqlDbType.Int).Value = dto.MedicalRecordID;
                        cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value = dto.IssueDate;

                        var medParam = cmd.Parameters.AddWithValue("@Medications", meds);
                        medParam.SqlDbType = SqlDbType.Structured;
                        medParam.TypeName = "dbo.DescribedMedicationType";

                      await  conx.OpenAsync();
                        var result = await cmd.ExecuteScalarAsync();

                        if (result != null && result != DBNull.Value)
                        {
                            return Convert.ToInt32(result);
                        }

                        return -1;
                    }

                }
            }
            catch (Exception e)
            {
                return -1;
            }
            

        }

        public static async Task<List<PriscriptionMedicalInfoDTO>> GetPrescriptionMedicalInfoAsync(int prescriptionID)
        {
            List<PriscriptionMedicalInfoDTO> records = new List<PriscriptionMedicalInfoDTO>();

            // Assuming your stored procedure name is SP_GetPrescriptionMedicalInfo
            using (SqlConnection conx = new SqlConnection(clsConnection.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SP_GetMedicalDataForPrintingPrescription", conx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PrescriptionID", prescriptionID); // Assuming you filter by this

                try
                {
                    await conx.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Safely read and convert every column to string based on your DTO
                            string medicationID = reader.IsDBNull(reader.GetOrdinal("MedicationID")) ? "" : reader.GetInt32(reader.GetOrdinal("MedicationID")).ToString();
                            string dosage = reader.IsDBNull(reader.GetOrdinal("Dosage")) ? "" : reader.GetValue(reader.GetOrdinal("Dosage")).ToString();
                            string frequency = reader.IsDBNull(reader.GetOrdinal("Frequancy")) ? "" : reader.GetValue(reader.GetOrdinal("Frequancy")).ToString();

                            // Formatting Dates (You can change the "yyyy-MM-dd" format to whatever you prefer)
                            string startDate = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("StartDate")).ToString("yyyy-MM-dd");
                            string endDate = reader.IsDBNull(reader.GetOrdinal("EndDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("EndDate")).ToString("yyyy-MM-dd");

                            string id = reader.IsDBNull(reader.GetOrdinal("ID")) ? "" : reader.GetValue(reader.GetOrdinal("ID")).ToString();
                            string medicationName = reader.IsDBNull(reader.GetOrdinal("MedicationName")) ? "" : reader.GetString(reader.GetOrdinal("MedicationName"));
                            string strength = reader.IsDBNull(reader.GetOrdinal("Strength")) ? "" : reader.GetValue(reader.GetOrdinal("Strength")).ToString();
                            string categoryName = reader.IsDBNull(reader.GetOrdinal("CategoryName")) ? "" : reader.GetString(reader.GetOrdinal("CategoryName"));
                            string formName = reader.IsDBNull(reader.GetOrdinal("FormName")) ? "" : reader.GetString(reader.GetOrdinal("FormName"));

                            // Create the DTO
                            PriscriptionMedicalInfoDTO record = new PriscriptionMedicalInfoDTO(
                                reader.GetInt32(reader.GetOrdinal("PrescriptionID")),
                                medicationID,
                                dosage,
                                frequency,
                                startDate,
                                endDate,
                                id,
                                medicationName,
                                strength,
                                categoryName,
                                formName
                            );

                            records.Add(record);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception (log it, etc.)
                    return null;
                }
            }
            return records;
        }


        public static async Task<PrescriptionPersonalInfoDTO> GetPersonalDataForPrintingPrescriptionAsync(int prescriptionID)
        {
            using (SqlConnection conx = new SqlConnection(clsConnection.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SP_GetPersonalDataForPrintingaPriscription", conx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PriscriptionID", prescriptionID); // Note the spelling used in your SP

                try
                {
                    await conx.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            // Safely handle nullable fields and convert them to string as defined in your DTO
                            string description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                ? "" : reader.GetString(reader.GetOrdinal("Description"));

                            string weight = reader.IsDBNull(reader.GetOrdinal("Weight"))
                                ? "" : reader.GetValue(reader.GetOrdinal("Weight")).ToString();

                            string height = reader.IsDBNull(reader.GetOrdinal("Height"))
                                ? "" : reader.GetValue(reader.GetOrdinal("Height")).ToString();

                            string pulse = reader.IsDBNull(reader.GetOrdinal("Pulse"))
                                ? "" : reader.GetValue(reader.GetOrdinal("Pulse")).ToString();

                            string temperature = reader.IsDBNull(reader.GetOrdinal("Temperature"))
                                ? "" : reader.GetValue(reader.GetOrdinal("Temperature")).ToString();

                            string bloodPressure = reader.IsDBNull(reader.GetOrdinal("BloodPressure"))
                                ? "" : reader.GetString(reader.GetOrdinal("BloodPressure"));

                            // Return the populated DTO
                            return new PrescriptionPersonalInfoDTO(
                                reader.GetInt32(reader.GetOrdinal("PrescriptionID")),
                                reader.GetString(reader.GetOrdinal("PatientName")),
                                reader.GetString(reader.GetOrdinal("DoctorName")),
                                reader.GetDateTime(reader.GetOrdinal("IssueDate")),
                                description,
                                weight,
                                height,
                                pulse,
                                temperature,
                                bloodPressure
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle exception (log it, etc.)
                    return null;
                }
            }

            // Return null if no record was found for the given ID
            return null;
        }
    }
}
