using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Components.Layout.NavMenu
{
    public class NavMenuModel
    {
        public string Title { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public string Key { get; set; }
        public bool HasSubmenu => SubMenus != null && SubMenus.Any();

        public List<SubMenuModel> SubMenus { get; set; }
    }

    public class SubMenuModel
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public SubMenuType Type { get; set; }
    }

    public enum SubMenuType
    {
        // POS
        ScanProduct,
        Cart,
        Discount,
        Payment,
        Receipt,

        // Inventory
        ManageProduct,
        Categories,
        ImportProduct,
        Barcode,

        // Purchase
        CreateOrder,
        ReceiveProduct,
        TrackOrder,
        CreditorsReport,

        // Reports
        SalesSummary,
        TopProducts,
        ProfitLoss,
        DebtorsCreditors,
        StaffPerformance,
        ReturnProducts,

            // User Management
        CreateUser,
        ManageRoles,
        ActivityLogs,

        // Customer
        AddCustomer,
        CustomerHistory,
        PointsSystem,
        MembershipLevels,

        // Promotion
        CreatePromotion,
        DiscountConditions,
        PromotionGroups,
        CouponSystem,

        // Finance
        DailyFinanceSummary,
        CashDrawer,
        RemitSummary,
        TaxReport,
        ExportReports,

        // Settings
        ShopSettings,
        TaxCurrencySettings,
        ReceiptSettings,
        DataBackup
    }
}
