using ChatApp.Domain.UserModal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Domain.Otp
{
    public class EmailOtp
    {
        [Key]
        public int Id { get; set; }

        public string Email { get; set; } = null!;

        public string OtpCode { get; set; } = null!;

        public bool IsActive { get; set; } = false;

        public DateTime? ModifiedAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public User? User { get; set; }


    }
}
