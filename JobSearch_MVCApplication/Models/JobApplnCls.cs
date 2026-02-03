using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class JobApplnCls
    {
        public int JobAppln_Id { set; get; }
        public int User_Id { set; get; }
        public int Job_Id { set; get; }
        public int Company_Id { set; get; }
        //[Required(ErrorMessage = "Enter the date")]
        public DateTime ApplnDate { set; get; }
        public string Status { set; get; }
        //[Required(ErrorMessage = "Upload Resume")]
        public string Resume { set; get; }

        public JobCls JobInfo { set; get; }
    }
}