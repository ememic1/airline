using System;
using System.Security.Cryptography;
using System.Text;

namespace SIAirline.Utils
{
    public static class TicketNumberGenerator
    {
        private static readonly char[] AllowedChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789".ToCharArray();
        private const int TicketNumberLength = 5;

        public static string Generate()
        {
            var result = new StringBuilder(TicketNumberLength);
            var random = new Random();

            for (int i = 0; i < TicketNumberLength; i++)
            {
                result.Append(AllowedChars[random.Next(0, AllowedChars.Length)]);
            }

            return result.ToString();
        }

        public static string GenerateSecure()
        {
            var result = new StringBuilder(TicketNumberLength);
            
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] data = new byte[TicketNumberLength];
                rng.GetBytes(data);
                
                for (int i = 0; i < TicketNumberLength; i++)
                {
                    result.Append(AllowedChars[data[i] % AllowedChars.Length]);
                }
            }
            
            return result.ToString();
        }
    }
}
