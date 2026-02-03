using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class JobCls
    {
        public int Job_Id { set; get; }
        public int companyId { set; get; }
        [Required(ErrorMessage = "Enter the job title")]
        public string job_title { set; get; }
        [Required(ErrorMessage = "Enter the experience(yrs)")]
        public string experience { set; get; }
        [Required(ErrorMessage = "Enter the skills")]
        public string skills { set; get; }
        [Required(ErrorMessage = "Enter the location")]
        public string Location { set; get; }

        [Required(ErrorMessage = "Enter the closing date")]
        public DateTime End_date { set; get; }
        [Required(ErrorMessage = "Enter the description for the job")]
        public string job_desc { set; get; }
        
        public string status { set; get; }
        public string jmsg { set; get; }
    }
}