using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;

namespace PROJECT.Controllers
{
    public class MeetingVenueController : Controller
    {
        private readonly string connectionString =
        "Data Source=LAPTOP-VTN324TK\\SQLEXPRESS;Initial Catalog=SEM_4_ASP_PROJECT;Integrated Security=True;TrustServerCertificate=True";

        private readonly IConfiguration _configuration;
        public MeetingVenueController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // LIST
        public IActionResult MeetingVenueList(string SearchText)
        {
            List<MeetingVenueModel> meetingVenueList = new List<MeetingVenueModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MeetingVenueModel meetingVenue = new MeetingVenueModel
                    {
                        MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]),
                        MeetingVenueName = reader["MeetingVenueName"].ToString(),

                        Created = reader["Created"] == DBNull.Value
                                  ? DateTime.Now
                                  : Convert.ToDateTime(reader["Created"]),

                        Modified = reader["Modified"] == DBNull.Value
                                   ? DateTime.Now
                                   : Convert.ToDateTime(reader["Modified"])
                    };

                    meetingVenueList.Add(meetingVenue);
                }
            }

            // 🔍 SEARCH LOGIC
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                meetingVenueList = meetingVenueList.Where(x =>
                    x.MeetingVenueName != null &&
                    x.MeetingVenueName.ToLower().Contains(SearchText)
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(meetingVenueList);
        }

        // ADD EDIT PAGE
        public IActionResult MeetingVenueAddEdit(int? id)
        {
            MeetingVenueModel model = new MeetingVenueModel();

            if (id != null)
            {
                using SqlConnection con = new(connectionString);

                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingVenueID", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                }
            }

            return View("MeetingVenueAddEdit", model);
        }

        // INSERT / UPDATE
        [HttpPost]
        public IActionResult Create(MeetingVenueModel model)
        {
            if (ModelState.IsValid)
            {
                using SqlConnection con = new(connectionString);

                SqlCommand cmd;

                if (model.MeetingVenueID == 0)
                {
                    cmd = new SqlCommand("PR_MOM_MeetingVenue_Insert", con);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_MeetingVenue_UpdateByPK", con);
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                }

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingVenueName", model.MeetingVenueName);

                con.Open();
                cmd.ExecuteNonQuery();

                return RedirectToAction("MeetingVenueList");
            }

            return View("MeetingVenueAddEdit", model);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            using SqlConnection con = new(connectionString);

            SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_DeleteByPK", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MeetingVenueID", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return RedirectToAction("MeetingVenueList");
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
                        cmd.CommandText = "PR_MOM_MeetingVenue_SelectAll";

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Meeting Venue List");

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
                            "MeetingVenueList.xlsx"
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("MeetingVenueList");
            }
        }   
    }
}