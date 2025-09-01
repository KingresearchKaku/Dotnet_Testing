using System.ComponentModel.DataAnnotations;

namespace StockMarket2026.Models.MobileUser
{


    //MobileUser Table
    public partial class MobileUser
    {
        [Key]
        public Guid MobileUserKey { get; set; }

        [Required]
        public string CountryCode { get; set; }

        [Required]
        public string MobileNumber { get; set; }


        [MaxLength(6)]
        public string Otp { get; set; }

        public bool IsOtpVerified { get; set; }

        public int OtpRetrivalCount { get; set; } // Rename for PascalCase convention

        public bool IsExistingUser { get; set; }


        public string? RefCode { get; set; }


        public string? UserName { get; set; }


        public string? UserEmailId { get; set; }


        public string? FcmToken { get; set; }

        public string? Version { get; set; }

        public string? DeviceType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastLoginTime { get; set; } = DateTime.Now;

        public DateTime LastLogoutTime { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public DateTime? DeletedAt { get; set; }

        public bool IsDeleted { get; set; } = false;
    }





}

