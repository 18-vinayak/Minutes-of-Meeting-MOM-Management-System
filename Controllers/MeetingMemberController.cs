using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using PROJECT.Models;
using System.Data;

namespace MOM.Controllers
{
    public class MeetingMemberController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingMemberController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }

        // ================= LIST =================
        public IActionResult MeetingMemberList(string SearchText)
        {
            List<MeetingMembers> list = new List<MeetingMembers>();

            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new MeetingMembers
                    {
                        MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]),
                        StaffName = reader["StaffName"].ToString(),
                        MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                        IsPresent = Convert.ToBoolean(reader["IsPresent"]),
                        Remarks = reader["Remarks"]?.ToString()
                    });
                }
            }

            // 🔍 SEARCH LOGIC
            if (!string.IsNullOrEmpty(SearchText))
            {
                SearchText = SearchText.ToLower();

                list = list.Where(x =>
                    (x.StaffName != null && x.StaffName.ToLower().Contains(SearchText)) ||
                    (x.Remarks != null && x.Remarks.ToLower().Contains(SearchText)) ||
                    x.MeetingDate.ToString("dd-MM-yyyy").Contains(SearchText)
                ).ToList();
            }

            ViewBag.SearchText = SearchText;

            return View(list);
        }

        // ================= DROPDOWN =================
        private void LoadDropdowns()
        {
            using (SqlConnection con = GetConnection())
            {
                con.Open();

                // ===== Meeting List =====
                List<SelectListItem> meetingList = new List<SelectListItem>();

                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    meetingList.Add(new SelectListItem
                    {
                        Value = reader["MeetingID"].ToString(),
                        Text = Convert.ToDateTime(reader["MeetingDate"]).ToString("dd-MM-yyyy")
                    });
                }

                reader.Close();

                ViewBag.MeetingList = meetingList;

                // ===== Staff List =====
                List<SelectListItem> staffList = new List<SelectListItem>();

                SqlCommand staffCmd = new SqlCommand("PR_MOM_Staff_SelectAll", con);
                staffCmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader staffReader = staffCmd.ExecuteReader();

                while (staffReader.Read())
                {
                    staffList.Add(new SelectListItem
                    {
                        Value = staffReader["StaffID"].ToString(),
                        Text = staffReader["StaffName"].ToString()
                    });
                }

                ViewBag.StaffList = staffList;
            }
        }

        // ================= ADD / EDIT =================
        public IActionResult MeetingMemberAddEdit(int? id)
        {
            LoadDropdowns();

            MeetingMembers model = new MeetingMembers();

            if (id != null && id > 0)
            {
                using (SqlConnection con = GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MeetingMemberID", id);

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                        model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                        model.StaffID = Convert.ToInt32(reader["StaffID"]);
                        model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                        model.Remarks = reader["Remarks"]?.ToString();
                    }
                }
            }

            return View(model);
        }

        // ================= SAVE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(MeetingMembers model)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View("MeetingMemberAddEdit", model);
            }

            using (SqlConnection con = GetConnection())
            {
                con.Open();

                SqlCommand cmd;

                if (model.MeetingMemberID > 0)
                {
                    cmd = new SqlCommand("PR_MOM_MeetingMember_UpdateByPK", con);
                    cmd.Parameters.AddWithValue("@MeetingMemberID", model.MeetingMemberID);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_MeetingMember_Insert", con);
                }

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                cmd.Parameters.AddWithValue("@IsPresent", model.IsPresent);
                cmd.Parameters.AddWithValue("@Remarks", (object?)model.Remarks ?? DBNull.Value);

                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("MeetingMemberList");
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            using (SqlConnection con = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingMemberID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("MeetingMemberList");
        }
    }
}