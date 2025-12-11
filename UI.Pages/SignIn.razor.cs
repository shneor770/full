// Models/IPanel.cs
using System.ComponentModel.DataAnnotations;

namespace TimeTable.UI.Pages
{
    public partial class SignIn
    {
        private LoginModel loginModel = new();
        private bool isLoading = false;
        private string errorMessage = "";

        private async Task HandleLogin()
        {
            isLoading = true;
            errorMessage = "";

            try
            {
                // סימולציה של קריאה לשרת
                await Task.Delay(1000);

                // בדיקה פשוטה (החלף בלוגיקה אמיתית)
                if (loginModel.Email == "user@example.com" && loginModel.Password == "password123")
                {
                    // התחברות מצליחה
                    errorMessage = "Login successful!";
                    // כאן תוסיף ניווט או שמירת טוקן
                }
                else
                {
                    errorMessage = "Invalid email or password";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
        }

        public class LoginModel
        {
            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Invalid email format")]
            public string Email { get; set; } = "";

            [Required(ErrorMessage = "Password is required")]
            [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
            public string Password { get; set; } = "";
        }
    }
}