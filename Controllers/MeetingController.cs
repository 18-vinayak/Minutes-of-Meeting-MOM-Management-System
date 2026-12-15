using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;

namespace PROJECT.Controllers
{
    public class MeetingController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // ===============================
        // LIST
        // ===============================
        public IActionResult MeetingList(string SearchText)
        {
            List<MeetingModel> list = new List<MeetingModel>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new MeetingModel
                    {
                        MeetingID = Convert.ToInt32(reader["MeetingID"]),
                        MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                        MeetingVenueName = reader["MeetingVenueName"].ToString(),
                        MeetingTypeName = reader["MeetingTypeName"].ToString(),
                        DepartmentName = reader["DepartmentName"].ToString(),
                        MeetingDescription = reader["MeetingDescription"].ToString(),
                        DocumentPath = reader["DocumentPath"].ToString(),
                        IsCancelled = Convert.ToBoolean(reader["IsCancelled"])
                    });
                }
            }

            // 🔍 SEARCH LOGIC
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                list = list.Where(x =>
                    (x.MeetingVenueName != null && x.MeetingVenueName.ToLower().Contains(SearchText)) ||
                    (x.MeetingTypeName != null && x.MeetingTypeName.ToLower().Contains(SearchText)) ||
                    (x.DepartmentName != null && x.DepartmentName.ToLower().Contains(SearchText)) ||
                    (x.MeetingDescription != null && x.MeetingDescription.ToLower().Contains(SearchText)) ||
                    x.MeetingDate.ToString("dd-MM-yyyy").Contains(SearchText)
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(list);
        }

        // ===============================
        // ADD / EDIT PAGE
        // ===============================
        public IActionResult MeetingAddEdit(int? id)
        {
            MeetingModel model = new MeetingModel();

            model.VenueList = GetVenueList();
            model.TypeList = GetMeetingTypeList();
            model.DepartmentList = GetDepartmentList();

            if (id != null)
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingID", id);

                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                        model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                        model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                        model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                        model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                        model.MeetingDescription = reader["MeetingDescription"].ToString();
                        model.DocumentPath = reader["DocumentPath"].ToString();
                    }
                }
            }

            return View(model);
        }

        // ===============================
        // INSERT / UPDATE
        // ===============================
        [HttpPost]
        public IActionResult Create(MeetingModel model)
        {
            if (!ModelState.IsValid)
            {
                model.VenueList = GetVenueList();
                model.TypeList = GetMeetingTypeList();
                model.DepartmentList = GetDepartmentList();

                return View("MeetingAddEdit", model);
            }

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;
                cmd.CommandType = CommandType.StoredProcedure;

                if (model.MeetingID == 0)
                {
                    cmd.CommandText = "PR_MOM_Meetings_Insert";
                }
                else
                {
                    cmd.CommandText = "PR_MOM_Meetings_UpdateByPK";
                    cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                }

                // Meeting Date Fix
                if (model.MeetingDate == DateTime.MinValue)
                    cmd.Parameters.AddWithValue("@MeetingDate", DateTime.Now);
                else
                    cmd.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);

                cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);

                // Description
                if (string.IsNullOrEmpty(model.MeetingDescription))
                    cmd.Parameters.AddWithValue("@MeetingDescription", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@MeetingDescription", model.MeetingDescription);

                // Document Path
                if (string.IsNullOrEmpty(model.DocumentPath))
                    cmd.Parameters.AddWithValue("@DocumentPath", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@DocumentPath", model.DocumentPath);

                cmd.Parameters.AddWithValue("@IsCancelled", model.IsCancelled);

                // Cancellation Date Fix
                if (model.CancellationDateTime.HasValue)
                    cmd.Parameters.AddWithValue("@CancellationDateTime", model.CancellationDateTime.Value);
                else
                    cmd.Parameters.AddWithValue("@CancellationDateTime", DBNull.Value);

                // Cancellation Reason
                if (string.IsNullOrEmpty(model.CancellationReason))
                    cmd.Parameters.AddWithValue("@CancellationReason", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@CancellationReason", model.CancellationReason);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("MeetingList");
        }

        // ===============================
        // DELETE
        // ===============================
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("MeetingList");
        }

        public List<SelectListItem> GetVenueList()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = reader["MeetingVenueID"].ToString(),
                        Text = reader["MeetingVenueName"].ToString()
                    });
                }
            }

            return list;
        }

        public List<SelectListItem> GetMeetingTypeList()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = reader["MeetingTypeID"].ToString(),
                        Text = reader["MeetingTypeName"].ToString()
                    });
                }
            }

            return list;
        }

        public List<SelectListItem> GetDepartmentList()
        {
            List<SelectListItem> list = new List<SelectListItem>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new SelectListItem
                    {
                        Value = reader["DepartmentID"].ToString(),
                        Text = reader["DepartmentName"].ToString()
                    });
                }
            }

            return list;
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
                        cmd.CommandText = "PR_MOM_Meetings_SelectAll";

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Meeting List");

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
                            "MeetingList.xlsx"
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("MeetingList");
            }
        }
    }
}