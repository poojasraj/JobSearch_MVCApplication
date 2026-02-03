using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class JobApplicationController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: JobApplication-Load Form
        public ActionResult Application_Pageload(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["cid"] = cid;
            TempData["jid"] = jid;
            Session["jid"] = jid;

            ObjectParameter op = new ObjectParameter("appliedcount", typeof(int));

            int userid = Convert.ToInt32(Session["uid"]);
            int jobid = Convert.ToInt32(Session["jid"]);

            dbobj.sp_CountofJobsApplied(userid, jobid, op);

            int countapply = Convert.ToInt32(op.Value);
            ViewBag.isapplied = countapply > 0;

            JobApplnCls applnCls;

            if (countapply > 0)
            {
                applnCls = GetApplndata(userid, jobid);
                ViewBag.Message = "Already Applied";
            }
            else
            {
                applnCls = GetJobDetailsOnly(jid);
                applnCls.User_Id = userid;
                applnCls.Job_Id = jid;
                applnCls.Company_Id = cid;
            }
            return View(applnCls);
        }
        //POST Submit Application
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Application_Click(JobApplnCls applncls,HttpPostedFileBase file)
        {
            int userId = Convert.ToInt32(Session["uid"]);
            int jobId = Convert.ToInt32(Session["jid"]);
            int companyId = Convert.ToInt32(Session["cid"]);

            if (ModelState.IsValid)
            {
           
                if (file.ContentLength > 0)
               
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Resume");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/Resume", fname);
                    applncls.Resume = fullpath;//set
                }
                applncls.ApplnDate = DateTime.Today;
                applncls.User_Id = userId;
                applncls.Job_Id = jobId;
                applncls.Company_Id = companyId;
                dbobj.sp_postApplication(applncls.User_Id, applncls.Job_Id, applncls.Company_Id, applncls.ApplnDate, "Apply", applncls.Resume);
                return RedirectToAction("Application_Pageload", 
                    new { jid = applncls.Job_Id, cid= applncls.Company_Id});
            }
            else
            {
                return View("Application_Pageload",applncls);
            }

            //return View("Application_Pageload", applncls);

        }
        private JobApplnCls GetJobDetailsOnly(int jobid)
        {
            var model = new JobApplnCls
            {
                JobInfo = new JobCls(),
                Job_Id = jobid
            };
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ApplicationDataConnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetJobDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@jid", jobid);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if(dr.Read())
                {
                    model.JobInfo.Job_Id = jobid;
                    model.JobInfo.companyId = Convert.ToInt32(dr["Company_Id"]);
                    model.JobInfo.job_title = dr["Job_title"].ToString();
                    model.JobInfo.experience = dr["experience_yrs"].ToString();
                    model.JobInfo.skills = dr["Skills"].ToString();
                    model.JobInfo.Location = dr["Location"].ToString();
                    model.JobInfo.job_desc = dr["Job_desc"].ToString();
                }
                con.Close();
            }
            return model;

        }

        private JobApplnCls GetApplndata(int userid, int jobid)
        {
            var obj = new JobApplnCls
            {
                JobInfo = new JobCls()
            };

            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["ApplicationDataConnection"].ConnectionString)) 
            {
                SqlCommand cmd = new SqlCommand("sp_GetApplicationDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", userid);
                cmd.Parameters.AddWithValue("@jid", jobid);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if(dr.HasRows && dr.Read())
                {
                    obj.User_Id = Convert.ToInt32(dr["User_Id"]);
                    obj.Job_Id = Convert.ToInt32(dr["Job_Id"]);
                    obj.Company_Id = Convert.ToInt32(dr["Company_Id"]);
                    obj.ApplnDate = Convert.ToDateTime(dr["Appln_Date"]);
                    obj.Resume = dr["Resume"].ToString();

                    obj.JobInfo.Job_Id = Convert.ToInt32(dr["Job_Id"]);      
                    obj.JobInfo.companyId = Convert.ToInt32(dr["Company_Id"]);

                    obj.JobInfo.job_title = dr["Job_title"].ToString();
                    obj.JobInfo.experience = dr["Experience_yrs"].ToString();
                    obj.JobInfo.skills = dr["Skills"].ToString();
                    obj.JobInfo.Location = dr["Location"].ToString();
                    obj.JobInfo.job_desc = dr["Job_desc"].ToString();
                }
                con.Close();
            }
            return obj;
        }
    }
}