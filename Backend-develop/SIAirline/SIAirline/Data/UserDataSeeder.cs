using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using BCrypt.Net;
using SIAirline.Models;

namespace SIAirline.Data 
{
    public static class UserDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // Using fixed hash values for seed data to prevent EF migrations from detecting changes
            // Real passwords: Admin, JohnD
            // These hashes were pre-generated to avoid creating different hashes on each migration
            string adminHash = "$2a$11$Nlgl9N78B0OdDUDEXPJtNebTWMs3bKHFGeLfdS18uEeP0Y5s2J7aW";  // "Admin"
            string johnHash = "$2a$11$CxkIX3QWITxGrkYjIxKoCu8VnV7Hd4wz3QP8Ttvjmq5nOaT02Sir6";   // "JohnD"

            modelBuilder.Entity<User>().HasData(
                // 1. Admin User
                new User
                {
                    Id = 1,
                    FirstName = "Admin",
                    LastName = "User",
                    Username = "admin",
                    PasswordHash = adminHash,
                    Email = "admin@siairline.com", 
                    Role = UserRole.Admin,
                    LastLogin = null, 
                    IsVerified = true,
                    VerificationToken = "",
                    ResetToken = "",
                    ResetTokenExpires = null
                },

                // 2. Employee User
                new User
                {
                    Id = 2,
                    FirstName = "John",
                    LastName = "Doe",
                    Username = "johnd",
                    PasswordHash = johnHash,
                    Email = "john.d@siairline.com",
                    Role = UserRole.Employee, 
                    LastLogin = null,
                    IsVerified = true, 
                    VerificationToken = "",
                    ResetToken = "",
                    ResetTokenExpires = null
                }
            );
        }
    }
}