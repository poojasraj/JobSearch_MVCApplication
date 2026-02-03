using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class CompanyController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: Company
        public ActionResult Company_Pageload()
        {
            return View();
        }
        public ActionResult Company_Click(CompanyCls compcls)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.sp_MaxLoginId().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;

                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.sp_CompReg(regid, compcls.name, compcls.phone, compcls.email, compcls.address, compcls.webaddress);
                dbobj.sp_LoginInsert(regid, compcls.username, compcls.password, "admin");
                compcls.adminmsg = "Successfully Inserted";
                return View("Company_Pageload", compcls);
            }
            return View("Company_Pageload",compcls );
        }
    }
}