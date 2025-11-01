using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarRentalForms.Pages
{
    public class BookingModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; } = string.Empty;

        [BindProperty]
        public string Car { get; set; } = string.Empty;

        [BindProperty]
        public int Days { get; set; }

        public string Message { get; set; } = string.Empty;

        public void OnPost()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Car) || Days <= 0)
            {
                Message = "Please fill out all fields correctly.";
                return;
            }

            Message = $"Thank you {Name}! You booked a {Car} for {Days} day(s).";
        }
    }
}

