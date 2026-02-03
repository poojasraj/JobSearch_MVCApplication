using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class LoginCls
    {
        [Required(ErrorMessage = "Enter the name")]
        public string username { set; get; }
        [Required(ErrorMessage = "Enter the password")]
        public string password { set; get; }
        public string msg { set; get; }
        public string ltype { set; get; }
    }
}