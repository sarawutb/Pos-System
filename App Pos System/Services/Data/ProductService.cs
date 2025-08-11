using App_Pos_System.Components.Pages.PosPage.ScanPage;
using App_Pos_System.Models;
using App_Pos_System.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Services.Data
{
    public class ProductService : IProductService
    {
        public Task<List<Product>> GetByBarcodeAsync(string barcodeInput)
        {
            List<Product> products = DummyProductData;

            var filtered = products
                //.Where(p => p.Barcode.Contains(barcodeInput))
                .ToList();

            return Task.FromResult(filtered);
        }

        private List<Product> DummyProductData => new()
        {
            new Product { Id = Guid.NewGuid(), Name = "นมถั่วเหลือง", Barcode = "10001", SellingPrice = 25 },
            new Product { Id = Guid.NewGuid(), Name = "ขนมปัง", Barcode = "10002", SellingPrice = 18 },
            new Product { Id = Guid.NewGuid(), Name = "ปลากระป๋อง", Barcode = "10003", SellingPrice = 30 }
        };
    }
}