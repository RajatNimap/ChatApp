using ChatApp.Domain.Otp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Domain.UserModal
{
    public class User
    {
        [Key]
        public int Id { get; set; } 
        [Required]
        public string Name { get; set; }   
        public int EmailId { get; set; }   
        public string? Bio { get; set; }
        public string? AvatarUrl { get; set; }
        public string?  IsActive { get; set; }
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedDate { get; set; } 
        public int? PhoneNumber { get; set; }
        public EmailOtp? EmailOtp { get; set; }
        public int EmailOtpId { get; set; } 

    }
}
