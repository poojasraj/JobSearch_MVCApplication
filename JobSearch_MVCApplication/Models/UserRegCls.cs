using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobSearch_MVCApplication.Models
{
    public class Location
    {
        public int locId { set; get; }
        public string locName { set; get; }
    }
    public class CheckBoxListHelper
    {
        public string Value { set; get; }
        public string Text { set; get; }
        public bool IsChecked { set; get; }
    }
    public class UserRegCls
    {
       
            [Required(ErrorMessage = "Select Location")]
            public int locId { set; get; }
            public string locName { set; get; }
            //Qualification : checkboxlist
            public List<CheckBoxListHelper> MyQual { set; get; }//to bind the items
            public string[] selectedqual { set; get; }//to save the items selected
            public string qualdetails { set; get; }

            [Required(ErrorMessage = "Enter the name")]
            public string name { set; get; }
            [Range(18, 50, ErrorMessage = "Enter the age")]
            public int age { set; get; }
            [Required(ErrorMessage = "Enter the address")]
            public string address { set; get; }
            [Required(ErrorMessage = "Enter the valid email")]
            public string email { set; get; }
            [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter the valid phone number")]
            public string phone { set; get; }
            [Required(ErrorMessage = "Enter the skills")]
            public string skill { set; get; }
            [Required(ErrorMessage = "Enter the experience in years")]
            public int experience { set; get; }
            public string workstatus { set; get; }
            public string photo { set; get; }
            public string username { set; get; }
            public string password { set; get; }
            [Compare("password", ErrorMessage = "Password Mismatch")]
            public string cpassword { set; get; }
            public string usermsg { set; get; }

        
    }
}