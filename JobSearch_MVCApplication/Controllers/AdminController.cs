using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class AdminController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: Admin
        public ActionResult Admin_Pageload()
        {
            int companyId = Convert.ToInt32(Session["uid"]);

            var list = dbobj.sp_GetAppliedUsers(companyId).ToList();

            var model = list.Select(r => new AppliedUsersViewModel
            {
                User_id = r.User_Id,
                Name = r.Name,
                Email = r.Email,
                Phone = r.Phone,
                Job_title = r.Job_title,
                Appln_Date = r.Appln_Date,
                Resume = r.Resume
            }).ToList();
            
            return View(model);
        }
    }
}