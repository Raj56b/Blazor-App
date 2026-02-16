using System;

namespace EventEase.Models
{
    /// <summary>
    /// Represents a user registration for an event
    /// </summary>
    public class UserRegistration
    {
        /// <summary>
        /// User's first name
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// User's last name
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// User's email address (required for login)
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// User's phone number
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// User's company
        /// </summary>
        public string Company { get; set; }

        /// <summary>
        /// User's job title (optional)
        /// </summary>
        public string JobTitle { get; set; } = string.Empty;

        /// <summary>
        /// Full name convenience property
        /// </summary>
        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>
        /// Validate the registration data
        /// </summary>
        public bool IsValid()
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(FirstName))
                return false;

            if (string.IsNullOrWhiteSpace(LastName))
                return false;

            if (string.IsNullOrWhiteSpace(Email))
                return false;

            if (string.IsNullOrWhiteSpace(Phone))
                return false;

            if (string.IsNullOrWhiteSpace(Company))
                return false;

            // Validate email format
            if (!IsValidEmail(Email))
                return false;

            // Validate phone format (basic check for digits)
            if (!IsValidPhone(Phone))
                return false;

            return true;
        }

        /// <summary>
        /// Validate email format
        /// </summary>
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validate phone format (at least 7 digits)
        /// </summary>
        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Remove common phone formatting characters
            var cleaned = phone.Replace("-", "").Replace(" ", "").Replace("(", "").Replace(")", "");
            
            // Check if it contains at least 7 digits
            var digitCount = cleaned.Count(char.IsDigit);
            return digitCount >= 7;
        }

        /// <summary>
        /// Get validation error message for a specific field
        /// </summary>
        public string GetValidationError(string fieldName)
        {
            return fieldName switch
            {
                nameof(FirstName) => string.IsNullOrWhiteSpace(FirstName) ? "First name is required" : "",
                nameof(LastName) => string.IsNullOrWhiteSpace(LastName) ? "Last name is required" : "",
                nameof(Email) => string.IsNullOrWhiteSpace(Email) ? "Email is required" : 
                                 !IsValidEmail(Email) ? "Please enter a valid email address" : "",
                nameof(Phone) => string.IsNullOrWhiteSpace(Phone) ? "Phone is required" : 
                                 !IsValidPhone(Phone) ? "Please enter a valid phone number (at least 7 digits)" : "",
                nameof(Company) => string.IsNullOrWhiteSpace(Company) ? "Company is required" : "",
                _ => ""
            };
        }
    }
}
