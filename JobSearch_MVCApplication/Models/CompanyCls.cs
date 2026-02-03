using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class CompanyCls
    {
        [Required(ErrorMessage = "Enter the name")]
        public string name { set; get; }
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid phone number")]
        public string phone { set; get; }
        [Required(ErrorMessage = "Enter the mail id")]
        public string email { set; get; }
        [Required(ErrorMessage = "Enter the address")]
        public string address { set; get; }
        [Required(ErrorMessage = "Enter the website address")]
        public string webaddress { set; get; }
        public string username { set; get; }
        public string password { set; get; }
        [Compare("password", ErrorMessage = "Password Mismatch")]
        public string cpassword { set; get; }
        public string adminmsg { set; get; }

    }
}