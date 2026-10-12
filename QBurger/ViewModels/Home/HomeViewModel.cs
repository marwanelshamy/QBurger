
using QBurger.Web.ViewModels.Menu;

namespace QBurger.ViewModels.Home
{
    public class HomeViewModel
    {
        public int BranchId { get; set; }
        public List<ProductCardViewModel> BestSellers { get; set; } = new();

        public string WhatsAppNumber { get; set; } = string.Empty;
        public string InstagramUrl { get; set; } = "https://www.instagram.com/q.burger.egypt";
        public string FacebookUrl { get; set; } = "https://www.facebook.com/q.burger.egypt";
        public string TikTokUrl { get; set; } = "https://www.tiktok.com/@q.burger";

        // Pre-formatted so the View doesn't need to do string manipulation in Razor
        public string WhatsAppLink =>
            $"https://wa.me/{WhatsAppNumber.Replace(" ", "").TrimStart('+')}";
    }
}