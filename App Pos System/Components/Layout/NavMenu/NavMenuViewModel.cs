using App_Pos_System.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Components.Layout.NavMenu
{
    public partial class NavMenuViewModel : BaseViewModel
    {
        public NavMenuViewModel()
        {
            InitMenu();
        }
        [ObservableProperty]
        List<NavMenuModel> allMenus;
        public void InitMenu()
        {
            allMenus = new()
            {
                new NavMenuModel
                {
                    Title = "ขายสินค้า",
                    Icon = "bi bi-cart-fill",
                    Key = "pos",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "สแกนบาร์โค้ด", Url = "pos/scan", Type = SubMenuType.ScanProduct },
                        new() { Title = "ตะกร้าสินค้า", Url = "pos/cart", Type = SubMenuType.Cart },
                        new() { Title = "ส่วนลดสินค้า", Url = "pos/discount", Type = SubMenuType.Discount },
                        new() { Title = "ชำระเงิน", Url = "pos/payment", Type = SubMenuType.Payment },
                        new() { Title = "พิมพ์ใบเสร็จ", Url = "pos/receipt", Type = SubMenuType.Receipt }
                    }
                },
                new NavMenuModel
                {
                    Title = "จัดการสินค้า",
                    Icon = "bi bi-box-seam",
                    Key = "inventory",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "เพิ่ม/แก้ไข/ลบ สินค้า", Url = "inventory/manage", Type = SubMenuType.ManageProduct },
                        new() { Title = "จัดหมวดหมู่", Url = "inventory/categories", Type = SubMenuType.Categories },
                        new() { Title = "นำเข้าสินค้า", Url = "inventory/import", Type = SubMenuType.ImportProduct },
                        new() { Title = "พิมพ์บาร์โค้ด", Url = "inventory/barcode", Type = SubMenuType.Barcode }
                    }
                },
                new NavMenuModel
                {
                    Title = "ใบสั่งซื้อสินค้า",
                    Icon = "bi bi-bar-chart-fill",
                    Key = "purchase",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "สร้างใบสั่งซื้อจากซัพพลายเออร์", Url = "purchase/create", Type = SubMenuType.CreateOrder },
                        new() { Title = "รับเข้าสินค้า", Url = "purchase/receive", Type = SubMenuType.ReceiveProduct },
                        new() { Title = "ติดตามสถานะใบสั่งซื้อ", Url = "purchase/status", Type = SubMenuType.TrackOrder },
                        new() { Title = "รายงานเจ้าหนี้/ยอดค้างชำระ", Url = "purchase/report", Type = SubMenuType.CreditorsReport }
                    }
                },
                new NavMenuModel
                {
                    Title = "รายงาน",
                    Icon = "bi bi-graph-up-arrow",
                    Key = "reports",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "รายงานยอดขายรายวัน/เดือน/ปี", Url = "reports/sales-summary", Type = SubMenuType.SalesSummary },
                        new() { Title = "สินค้าขายดี/สินค้าคงเหลือ", Url = "reports/top-product", Type = SubMenuType.TopProducts },
                        new() { Title = "รายงานกำไรขาดทุน", Url = "reports/profit-loss", Type = SubMenuType.ProfitLoss },
                        new() { Title = "รายงานลูกหนี้/เจ้าหนี้", Url = "reports/debtors-creditors", Type = SubMenuType.DebtorsCreditors },
                        new() { Title = "รายงานพนักงาน (ยอดขายต่อคน)", Url = "reports/staff-performance", Type = SubMenuType.StaffPerformance },
                        new() { Title = "รายงานการคืนสินค้า", Url = "reports/return-products", Type = SubMenuType.ReturnProducts }
                    }
                },
                new NavMenuModel
                {
                    Title = "จัดการพนักงาน/ผู้ใช้งาน",
                    Icon = "bi bi-person-badge-fill",
                    Key = "user-management",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "สร้างบัญชีผู้ใช้", Url = "users/create", Type = SubMenuType.CreateUser },
                        new() { Title = "กำหนดสิทธิ์", Url = "users/roles", Type = SubMenuType.ManageRoles },
                        new() { Title = "บันทึกการเข้าใช้งาน/ล็อกกิจกรรม", Url = "users/logs", Type = SubMenuType.ActivityLogs }
                    }
                },
                new NavMenuModel
                {
                    Title = "จัดการลูกค้า",
                    Icon = "bi bi-people-fill",
                    Key = "customer-management",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "เพิ่มข้อมูลลูกค้า", Url = "customers/add", Type = SubMenuType.AddCustomer },
                        new() { Title = "ประวัติการซื้อของลูกค้า", Url = "customers/history", Type = SubMenuType.CustomerHistory },
                        new() { Title = "ระบบสะสมแต้ม/Member", Url = "customers/points", Type = SubMenuType.PointsSystem },
                        new() { Title = "ระบบบัตรส่วนลด/ระดับลูกค้า", Url = "customers/membership-level", Type = SubMenuType.MembershipLevels }
                    }
                },
                new NavMenuModel
                {
                    Title = "จัดการโปรโมชั่น",
                    Icon = "bi bi-tags-fill",
                    Key = "promotion-management",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "สร้างโปรโมชั่นตามช่วงเวลา", Url = "promotions/create", Type = SubMenuType.CreatePromotion },
                        new() { Title = "เงื่อนไขส่วนลด", Url = "promotions/conditions", Type = SubMenuType.DiscountConditions },
                        new() { Title = "โปรโมชั่นกลุ่มสินค้า/สินค้าเฉพาะ", Url = "promotions/groups", Type = SubMenuType.PromotionGroups },
                        new() { Title = "ระบบคูปอง/โค้ดส่วนลด", Url = "promotions/coupons", Type = SubMenuType.CouponSystem }
                    }
                },
                new NavMenuModel
                {
                    Title = "การเงิน / บัญชี",
                    Icon = "bi bi-cash-coin",
                    Key = "finance",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "รายงานยอดเงินเข้า-ออกต่อวัน", Url = "finance/daily-summary", Type = SubMenuType.DailyFinanceSummary },
                        new() { Title = "รายงานเงินสดในลิ้นชัก", Url = "finance/cash-drawer", Type = SubMenuType.CashDrawer },
                        new() { Title = "การสรุปยอดส่งเงินต่อวัน", Url = "finance/remit-summary", Type = SubMenuType.RemitSummary },
                        new() { Title = "รายงานภาษี (VAT/ภ.พ.30)", Url = "finance/tax-report", Type = SubMenuType.TaxReport },
                        new() { Title = "Export Excel/PDF", Url = "finance/export", Type = SubMenuType.ExportReports }
                    }
                },
                new NavMenuModel
                {
                    Title = "การตั้งค่า",
                    Icon = "bi bi-gear-fill",
                    Key = "settings",
                    SubMenus = new List<SubMenuModel>
                    {
                        new() { Title = "ตั้งค่าร้านค้า", Url = "settings/shop", Type = SubMenuType.ShopSettings },
                        new() { Title = "การตั้งค่าภาษี, สกุลเงิน", Url = "settings/tax-currency", Type = SubMenuType.TaxCurrencySettings },
                        new() { Title = "ตั้งค่าการพิมพ์ใบเสร็จ", Url = "settings/receipt", Type = SubMenuType.ReceiptSettings },
                        new() { Title = "สำรองข้อมูล/นำเข้าข้อมูล", Url = "settings/backup", Type = SubMenuType.DataBackup }
                    }
                }
            };
        }
    }
}
