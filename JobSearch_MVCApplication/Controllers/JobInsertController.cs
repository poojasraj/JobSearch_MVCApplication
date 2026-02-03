using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class JobInsertController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: JobInsert
        public ActionResult JobInsert_Pageload()
        {
            return View();
        }
        public ActionResult JobInsert_Click(JobCls objcls)
        {
            if (ModelState.IsValid)
            {
                string status = "Available";

                int company_id = Convert.ToInt32(Session["uid"]);

                dbobj.sp_insertjob(company_id, objcls.job_title, objcls.experience, objcls.skills, objcls.Location,
                    objcls.End_date, objcls.job_desc, status);
                objcls.jmsg = "Successfully Inserted";
                return View("JobInsert_Pageload", objcls);
            }
            return View("JobInsert_Pageload", objcls);
        }
    }
}