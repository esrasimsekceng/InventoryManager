using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace DepoStok.Models
{
    public class LoginLog
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public DateTime LoginDate { get; set; }

        public virtual IdentityUser User { get; set; }
    }
}