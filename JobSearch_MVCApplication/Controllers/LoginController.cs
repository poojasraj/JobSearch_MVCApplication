using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class LoginController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: Login
        public ActionResult Login_Pageload()
        {
            return View();
        }
        public ActionResult CompanyHome()
        {
            return View();
        }
        public ActionResult Login_Click(LoginCls logcls)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.sp_LoginCountId(logcls.username, logcls.password).First();
                if (val == 1)
                {
                    var uid = dbobj.sp_LoginId(logcls.username, logcls.password).FirstOrDefault();
                    Session["uid"] = uid;
                    

                    string lt = dbobj.sp_LoginType(logcls.username, logcls.password).FirstOrDefault();
                    //Session["logintype"] = lt;
                    if (lt == "user")
                    {
                        //Session["uid"] = regId;
                        return RedirectToAction("JobView_Pageload", "JobView");
                    }
                    else if (lt == "admin")
                    {
                        //Session["cid"] = regId;
                        return RedirectToAction("CompanyHome");
                    }
                }
                else
                {
                    ModelState.Clear();
                    logcls.msg = "Invalid Username and password";
                    return View("Login_Pageload", logcls);
                }
            }
            else
            {
                ModelState.Clear();
                logcls.msg = "Invalid Username and password";
                return View("Login_Pageload", logcls);
            }
            return View("Login_Pageload", logcls);
        }
    }
    
}