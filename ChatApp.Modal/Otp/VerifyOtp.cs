using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Modal.Otp
{
    public class VerifyOtp
    {
        [Required]
        public int OtpVerification { get; set; }
    }


}
