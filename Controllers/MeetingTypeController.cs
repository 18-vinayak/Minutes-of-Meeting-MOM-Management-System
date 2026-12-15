using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;
using ClosedXML.Excel;

namespace PROJECT.Controllers
{
    public class MeetingTypeController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingTypeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // ================= LIST =================
        public IActionResult MeetingTypeList(string SearchText)
        {
            List<MeetingTypeModel> meetingTypeList = new List<MeetingTypeModel>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    meetingTypeList.Add(new MeetingTypeModel
                    {
                        MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]),
                        MeetingTypeName = reader["MeetingTypeName"].ToString(),
                        Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = reader["Modified"] == DBNull.Value ? null : Convert.ToDateTime(reader["Modified"])
                    });
                }
            }

            // 🔍 SEARCH LOGIC
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                meetingTypeList = meetingTypeList.Where(x =>
                    (x.MeetingTypeName != null && x.MeetingTypeName.ToLower().Contains(SearchText)) ||
                    (x.Remarks != null && x.Remarks.ToLower().Contains(SearchText))
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(meetingTypeList);
        }

        // ================= ADD / EDIT =================
        public IActionResult MeetingTypeAddEdit(int? id)
        {
            MeetingTypeModel model = new MeetingTypeModel();

            if (id != null)
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingTypeID", id);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                        model.MeetingTypeName = reader["MeetingTypeName"].ToString();

                        model.Remarks = reader["Remarks"] == DBNull.Value
                            ? null
                            : reader["Remarks"].ToString();
                    }
                }
            }

            return View(model);
        }

        // ================= INSERT / UPDATE =================
        [HttpPost]
        [HttpPost]
        public IActionResult Create(MeetingTypeModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("MeetingTypeAddEdit", model);
            }

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd;

                if (model.MeetingTypeID == 0)
                {
                    // ✅ INSERT
                    cmd = new SqlCommand("PR_MOM_MeetingType_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);

                    if (string.IsNullOrEmpty(model.Remarks))
                        cmd.Parameters.AddWithValue("@Remarks", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@Remarks", model.Remarks);

                    // ✅ REQUIRED for INSERT
                    cmd.Parameters.AddWithValue("@Modified", DBNull.Value);
                }
                else
                {
                    // ✅ UPDATE (NO @Modified HERE)
                    cmd = new SqlCommand("PR_MOM_MeetingType_UpdateByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                    cmd.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);

                    if (string.IsNullOrEmpty(model.Remarks))
                        cmd.Parameters.AddWithValue("@Remarks", DBNull.Value);
                    else
                        cmd.Parameters.AddWithValue("@Remarks", model.Remarks);
                }

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("MeetingTypeList");
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                // 🔍 STEP 1: Check if MeetingType is used in Meetings
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM MOM_Meetings WHERE MeetingTypeID = @MeetingTypeID", con);

                checkCmd.Parameters.AddWithValue("@MeetingTypeID", id);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // ❌ Cannot delete
                    TempData["ErrorMessage"] = "Cannot delete! This Meeting Type is already used in Meetings.";
                    return RedirectToAction("MeetingTypeList");
                }

                // ✅ Safe to delete
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingTypeID", id);

                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "Deleted successfully!";
            return RedirectToAction("MeetingTypeList");
        }

        public IActionResult ExportToExcel()
        {
            try
            {
                DataTable dt = new DataTable();
                string? connStr = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    using (SqlCommand cmd = conn.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "PR_MOM_MeetingType_SelectAll";

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Meeting Type List");

                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dt.Columns[i].ColumnName;
                        worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                    }

                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            worksheet.Cell(row + 2, col + 1).Value = dt.Rows[row][col]?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);

                        return File(
                            stream.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            "MeetingTypeList.xlsx"
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("MeetingTypeList");
            }
        }
    }
}