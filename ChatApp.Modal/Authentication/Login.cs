using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Modal.Authentication
{
    public class Login
    {
        [Required]
        public int Number {  get; set; }  
        
    }
}
