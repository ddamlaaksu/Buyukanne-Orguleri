namespace BuyukanneOrguleri.Web.Models
{
    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }

        public int TotalCategories { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalOrderAmount { get; set; }
    }
}