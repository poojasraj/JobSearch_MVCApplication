using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class JobViewController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: JobView
        public ActionResult JobView_Pageload()
        {
            if (Session["uid"] == null)
            {
                return RedirectToAction("Login_Pageload", "Login");
            }

            DisableExpiredJobs();

            JobViewModel vm = new JobViewModel
            {
                Jobs = new JobCls(),
                JobSearch = GetAllJobs()
            };
            return View(vm);
        }
        public List<JobCls> GetAllJobs()
        {
            List<JobCls> joblist = new List<JobCls>();

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBJoblist"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_joblist", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    JobCls job = new JobCls()
                    {
                        Job_Id = Convert.ToInt32(dr["Job_Id"]),
                        companyId = Convert.ToInt32(dr["Company_Id"]),
                        job_title = dr["Job_title"].ToString(),
                        experience = dr["Experience_yrs"].ToString(),
                        skills = dr["Skills"].ToString(),
                        Location = dr["Location"].ToString(),
                        End_date = Convert.ToDateTime(dr["End_Date"]),
                        job_desc = dr["Job_desc"].ToString()
                    };
                    joblist.Add(job);
                }
            }
            return joblist;
        }
        public ActionResult JobSearch_Click(JobViewModel objcls)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(objcls.Jobs.skills))
            {
                qry += " and Skills like '%" + objcls.Jobs.skills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(objcls.Jobs.job_title))
            {
                qry += " and Job_title like '%" + objcls.Jobs.job_title + "%'";
            }
            if (!string.IsNullOrWhiteSpace(objcls.Jobs.experience))
            {
                qry += " and Experience_yrs like '%" + objcls.Jobs.experience + "%'";
            }
            if (!string.IsNullOrWhiteSpace(objcls.Jobs.Location))
            {
                qry += " and Location like '%" + objcls.Jobs.Location + "%'";
            }

            return View("JobView_Pageload", getdata(objcls, qry));
        }
        private JobViewModel getdata(JobViewModel objcls, string qry)
        {
            //List<JobCls> listjob = new List<JobCls>();

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["TestDataConnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_JobSearch", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var listjob = new JobViewModel();
                listjob.JobSearch = new List<JobCls>();

                while (dr.Read())
                {
                    JobCls jlist = new JobCls();
                    {
                        jlist.companyId = Convert.ToInt32(dr["Company_Id"].ToString());
                        jlist.job_title = dr["Job_title"].ToString();
                        jlist.experience = dr["Experience_yrs"].ToString();
                        jlist.skills = dr["Skills"].ToString();
                        jlist.Location = dr["Location"].ToString();
                        jlist.End_date = Convert.ToDateTime(dr["End_Date"].ToString());
                        jlist.job_desc = dr["Job_Desc"].ToString();
                    }
                    listjob.JobSearch.Add(jlist);
                }
                con.Close();
                return listjob;
            }
        }
        public void DisableExpiredJobs()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBJoblist"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetExpiredJobs", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}