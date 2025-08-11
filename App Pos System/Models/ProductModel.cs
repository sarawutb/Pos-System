using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Models
{
    public class Product
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // ข้อมูลพื้นฐาน
        public string Name { get; set; }           // ชื่อสินค้า
        public string Code { get; set; }           // รหัสสินค้า (SKU)
        public string Barcode { get; set; }        // บาร์โค้ด

        // หน่วยนับ & ราคา
        public string Unit { get; set; }           // หน่วย เช่น ชิ้น, ขวด, แพ็ค
        public decimal CostPrice { get; set; }     // ราคาทุน
        public decimal SellingPrice { get; set; }  // ราคาขายปกติ
        public decimal? MemberPrice { get; set; }  // ราคาสมาชิก (ถ้ามี)
        public decimal? WholesalePrice { get; set; } // ราคาขายส่ง (ถ้ามี)

        // คลังสินค้า
        public int StockQuantity { get; set; }     // คงเหลือในสต็อก
        public int ReorderPoint { get; set; }      // แจ้งเตือนเมื่อถึงจุดสั่งซื้อ

        // วันหมดอายุ (สำหรับของสดหรือยา)
        public DateTime? ExpirationDate { get; set; }

        // หมวดหมู่ / ยี่ห้อ
        public Guid? CategoryId { get; set; }
        public Category Category { get; set; }

        public Guid? BrandId { get; set; }
        public Brand Brand { get; set; }

        // โปรโมชัน
        public bool IsPromotionActive { get; set; }
        public decimal? PromotionPrice { get; set; }
        public DateTime? PromotionStart { get; set; }
        public DateTime? PromotionEnd { get; set; }

        // สถานะ
        public bool IsActive { get; set; } = true;

        // รายละเอียดเพิ่มเติม
        public string Description { get; set; }

        // รูปภาพสินค้า
        public string ImageUrl { get; set; }

        // สินค้าแบบแพ็ค (Product Bundles)
        public bool IsBundle { get; set; }
        public List<ProductBundleItem> BundleItems { get; set; } = new();
    }
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public List<Product> Products { get; set; }
    }
    public class Brand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
    public class ProductBundleItem
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }
    public class CartItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Barcode { get; set; }
        public decimal SellingPrice { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
