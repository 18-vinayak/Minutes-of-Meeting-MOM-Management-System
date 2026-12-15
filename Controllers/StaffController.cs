using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;

namespace MOM.Controllers
{
    public class StaffController : Controller
    {
        private readonly IConfiguration _configuration;

        public StaffController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult StaffList(string SearchText)
        {
            List<StaffModel> stafflist = new List<StaffModel>();

            using (SqlConnection sqlConnection =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand sqlCommand = new SqlCommand("PR_MOM_Staff_SelectAll", sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlConnection.Open();

                SqlDataReader reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    stafflist.Add(new StaffModel
                    {
                        StaffID = Convert.ToInt32(reader["StaffID"]),
                        StaffName = reader["StaffName"].ToString(),
                        MobileNo = reader["MobileNo"].ToString(),
                        EmailAddress = reader["EmailAddress"].ToString(),
                        Remarks = reader["Remarks"].ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        DepartmentName = reader["DepartmentName"].ToString()
                    });
                }
            }

            // ✅ SEARCH FILTER (MAIN LOGIC)
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                stafflist = stafflist.Where(x =>
                    (x.StaffName != null && x.StaffName.ToLower().Contains(SearchText)) ||
                    (x.MobileNo != null && x.MobileNo.ToLower().Contains(SearchText)) ||
                    (x.EmailAddress != null && x.EmailAddress.ToLower().Contains(SearchText))
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(stafflist);
        }

        // ================= DELETE =================
        public IActionResult Delete(int StaffId)
        {
            using (SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffID", StaffId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("StaffList");
        }

        // ================= ADD / EDIT PAGE =================
        public IActionResult StaffAddEdit(int? id)
        {
            ViewBag.DepartmentList = FillDepartmentDropDown();

            if (id == null)
                return View(new StaffModel());

            StaffModel model = new StaffModel();

            using (SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StaffID", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.StaffID = Convert.ToInt32(reader["StaffID"]);
                    model.StaffName = reader["StaffName"].ToString();
                    model.MobileNo = reader["MobileNo"].ToString();
                    model.EmailAddress = reader["EmailAddress"].ToString();
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.Remarks = reader["Remarks"].ToString();
                }
            }

            return View(model);
        }

        // ================= CREATE / UPDATE =================
        [HttpPost]
        public IActionResult Save(StaffModel model)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = con;
                    cmd.CommandType = CommandType.StoredProcedure;

                    // INSERT
                    if (model.StaffID == 0)
                    {
                        cmd.CommandText = "PR_MOM_Staff_Insert";
                    }
                    // UPDATE
                    else
                    {
                        cmd.CommandText = "PR_MOM_Staff_UpdateByPK";
                        cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                    }

                    cmd.Parameters.AddWithValue("@StaffName", model.StaffName);
                    cmd.Parameters.AddWithValue("@MobileNo", model.MobileNo);
                    cmd.Parameters.AddWithValue("@EmailAddress", model.EmailAddress);
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                    cmd.Parameters.AddWithValue("@Remarks", model.Remarks ?? (object)DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                return RedirectToAction("StaffList");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.DepartmentList = FillDepartmentDropDown();
                return View("StaffAddEdit", model);
            }
        }

        // ================= DROPDOWN =================
        public List<SelectListItem> FillDepartmentDropDown()
        {
            List<SelectListItem> departmentList = new List<SelectListItem>();

            using (SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    departmentList.Add(new SelectListItem
                    {
                        Text = reader["DepartmentName"].ToString(),
                        Value = reader["DepartmentID"].ToString()
                    });
                }
            }

            return departmentList;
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
                        cmd.CommandText = "PR_MOM_Staff_SelectAll";

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Staff List");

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
                            "StaffList.xlsx"
                        );
                    }
                }
            }
           
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("StaffList");
            }
        }
    }
}