using Microsoft.AspNetCore.Mvc;

namespace myapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResturantPickerController : ControllerBase
    {
        [HttpPost("SteakhouseVeganOrStreetFood/{Category}")]
        public string Picker(string Category)
        {
            if (string.IsNullOrWhiteSpace(Category))
                return "Please choose a category: 'Steakhouse', 'Vegan', or 'Street Food'";
            var cat = Category.Trim().ToLower();
            Random rng = new Random();
            if (cat == "steakhouse")
            {
                string[] steak = { "Ember & Oak", "Sizzling Fork", "Blackstone Chophouse" };
                return steak[rng.Next(steak.Length)];
            }
            if (cat == "vegan")
            {
                string[] veg = { "Green Harbor Vegan Café", "Garden Pulse Bistro", "Sprout & Seed" };
                return veg[rng.Next(veg.Length)];
            }
            if (cat == "street food")
            {
                string[] street = { "Rolling Wok Street Eats", "Midnight Taco Cart", "Noodle Alley" };
                return street[rng.Next(street.Length)];
            }
            return "Please choose a category: 'Steakhouse', 'Vegan', or 'Street Food'";
        }
    }
}
