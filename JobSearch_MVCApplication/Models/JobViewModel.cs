using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class JobViewModel
    {
        public JobCls Jobs { set; get; }
        public List<JobCls> JobSearch { set; get; }
    }
}