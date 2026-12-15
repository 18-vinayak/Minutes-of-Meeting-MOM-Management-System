using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;

namespace MOM.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly string connectionString = "Data Source=LAPTOP-VTN324TK\\SQLEXPRESS;Initial Catalog=SEM_4_ASP_PROJECT;Integrated Security=True;TrustServerCertificate=True";
        private readonly IConfiguration _configuration;
        public DepartmentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult DepartmentList(string SearchText)
        {
            List<DepartmentModel> list = new List<DepartmentModel>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new DepartmentModel
                    {
                        DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                        DepartmentName = reader["DepartmentName"].ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = reader["Modified"] as DateTime?
                    });
                }
            }

            // 🔍 SEARCH
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                list = list.Where(x =>
                    x.DepartmentName != null &&
                    x.DepartmentName.ToLower().Contains(SearchText)
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(list);
        }

        public IActionResult DepartmentAddEdit(int? id)
        {
            if (id == null)
                return View(new DepartmentModel());

            DepartmentModel model = new DepartmentModel();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentID", id);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.DepartmentName = reader["DepartmentName"].ToString();
                }
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Save(DepartmentModel model)
        {
            using (SqlConnection con =
                new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.DepartmentID == 0)
                    cmd = new SqlCommand("PR_MOM_Department_Insert", con);
                else
                    cmd = new SqlCommand("PR_MOM_Department_UpdateByPK", con);

                cmd.CommandType = CommandType.StoredProcedure;

                if (model.DepartmentID != 0)
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);

                cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("DepartmentList");
        }

        public IActionResult Delete(int DepartmentID)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    using (SqlCommand cmd = new SqlCommand("PR_MOM_Department_DeleteByPK", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DepartmentID", DepartmentID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                TempData["SuccessMessage"] = "Department deleted successfully.";
            }
            catch
            {
                TempData["ErrorMessage"] = "Cannot delete this department because staff members are assigned to it.";
            }

            return RedirectToAction("DepartmentList");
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
                        cmd.CommandText = "PR_MOM_Department_SelectAll";

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            dt.Load(dr);
                        }
                    }
                }

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Department List");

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
                            "DepartmentList.xlsx"
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error exporting data: " + ex.Message;
                return RedirectToAction("DepartmentList");
            }
        }
    }
}