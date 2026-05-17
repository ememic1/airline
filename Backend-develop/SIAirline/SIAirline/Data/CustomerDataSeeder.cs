using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using BCrypt.Net;
using SIAirline.Models;

namespace SIAirline.Data 
{
    public static class CustomerDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // Using fixed hash values for seed data to prevent EF migrations from detecting changes
            // Real passwords: JaneS, PeterJ
            // These hashes were pre-generated to avoid creating different hashes on each migration
            string janeHash = "$2a$11$kcMAQNFUUOu4RPrrrMPDVeb0aIhu0rpwWpiGjWqjWUQCkDfe/OHbq";   // "JaneS"
            string peterHash = "$2a$11$dPo2Tc8tRN186GObiheaNOTRnPD4oe1Lzd1WQpzyOMx8kbEXf4hIe";  // "PeterJ"

            modelBuilder.Entity<Customer>().HasData(
                // 1. Customer User 1
                new Customer
                {
                    Id = 1,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Username = "janes",
                    PasswordHash = janeHash,
                    Email = "jane.s@siairline.com",
                    LastLogin = null,
                    IsVerified = true,
                    VerificationToken = "",
                    ResetToken = "",
                    ResetTokenExpires = null
                },

                // 2. Customer User 2
                new Customer
                {
                    Id = 2,
                    FirstName = "Peter",
                    LastName = "Jones",
                    Username = "peterj",
                    PasswordHash = peterHash,
                    Email = "peter.j@siairline.com",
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