using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobSearch_MVCApplication.Models;

namespace JobSearch_MVCApplication.Controllers
{
    public class UserRegController : Controller
    {
        Job_SearchMVC_DBEntities dbobj = new Job_SearchMVC_DBEntities();
        // GET: UserReg
        public ActionResult UserReg_Pageload()
        {
            List<Location> loclist = new List<Location>
            {
                new Location { locId = 1, locName = "Kerala" },
                new Location { locId = 2, locName = "TamilNadu" },
                new Location { locId = 3, locName = "Karnataka" },
                new Location { locId = 4, locName = "Haryana" },
                new Location { locId = 5, locName = "NewDelhi" },
                new Location { locId = 6, locName = "Jharkhand" },
                new Location { locId = 7, locName = "Gujrat" }
            };
            ViewBag.SelLocation = new SelectList(loclist, "locId", "locName");

            //CheckBoxList
            UserRegCls user = new UserRegCls();
            user.MyQual = getQualificationData();
            return View(user);
        }
        public List<CheckBoxListHelper> getQualificationData()
        {
            List<CheckBoxListHelper> quallist = new List<CheckBoxListHelper>
            {
                new CheckBoxListHelper{Value="SSLC",Text="SSLC",IsChecked=true},
                new CheckBoxListHelper{Value="PLUS TWO",Text="PLUS TWO",IsChecked=false},
                new CheckBoxListHelper{Value="BCA",Text="BCA",IsChecked=false},
                new CheckBoxListHelper{Value="BTECH",Text="BTECH",IsChecked=false},
                new CheckBoxListHelper{Value="BSC",Text="BSC",IsChecked=false},
                new CheckBoxListHelper{Value="MCA",Text="MCA",IsChecked=false},
                new CheckBoxListHelper{Value="MTECH",Text="MTECH",IsChecked=false},
                new CheckBoxListHelper{Value="MSC",Text="MSC",IsChecked=false},
            };
            return quallist;
        }
          
        
        public ActionResult UserReg_Click(UserRegCls usercls, HttpPostedFileBase file, FormCollection form)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/Photos");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/Photos", fname);
                    usercls.photo = fullpath;//set
                }
                List<Location> loclist = new List<Location>
                {
                    new Location { locId = 1, locName = "Kerala" },
                    new Location { locId = 2, locName = "TamilNadu" },
                    new Location { locId = 3, locName = "Karnataka" },
                    new Location { locId = 4, locName = "Haryana" },
                    new Location { locId = 5, locName = "NewDelhi" },
                    new Location { locId = 6, locName = "Jharkhand" },
                    new Location { locId = 7, locName = "Gujrat" }
                };
                ViewBag.SelLocation = new SelectList(loclist, "locId", "locName");
                usercls.MyQual = getQualificationData();//get

                int selectedId = Convert.ToInt32(form["ddlstate"]);
                Location selectedItem = loclist.FirstOrDefault(c => c.locId == selectedId);
                usercls.locId = selectedItem.locId;//set Id
                usercls.locName = selectedItem.locName;//set name

                var qualid = string.Join(",", usercls.selectedqual);
                usercls.qualdetails = qualid;//set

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

                dbobj.sp_UserReg(regid, usercls.name, usercls.age, usercls.address, usercls.email, usercls.phone, usercls.skill,
                    usercls.experience, usercls.qualdetails, usercls.workstatus, usercls.photo, usercls.locName);
                dbobj.sp_LoginInsert(regid, usercls.username, usercls.password, "user");
                usercls.usermsg = "Successfully Inserted";
                return View("UserReg_Pageload", usercls);
            }
            else
            {
                List<Location> loclist = new List<Location>
                {
                    new Location { locId = 1, locName = "Kerala" },
                    new Location { locId = 2, locName = "TamilNadu" },
                    new Location { locId = 3, locName = "Karnataka" },
                    new Location { locId = 4, locName = "Haryana" },
                    new Location { locId = 5, locName = "NewDelhi" },
                    new Location { locId = 6, locName = "Jharkhand" },
                    new Location { locId = 7, locName = "Gujrat" }
                };
                ViewBag.SelLocation = new SelectList(loclist, "locId", "locName");
                usercls.MyQual = getQualificationData();
            }
            return View("UserReg_Pageload", usercls);
        }
    }
    
}