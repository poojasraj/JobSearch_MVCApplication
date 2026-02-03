using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class AppliedUsersViewModel
    {
        public int User_id { set; get; }
        public string Name { set; get; }
        public string Email { set; get; }
        public string Phone { set; get; }
        public string Job_title { set; get; }
        public DateTime Appln_Date { set; get; }
        public string Resume { set; get; }
    }
}