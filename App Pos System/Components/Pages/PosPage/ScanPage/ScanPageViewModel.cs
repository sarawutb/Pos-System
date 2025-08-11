using App_Pos_System.Models;
using App_Pos_System.Services.Interface;
using App_Pos_System.ViewModels;

namespace App_Pos_System.Components.Pages.PosPage.ScanPage
{
    public partial class ScanPageViewModel : BaseViewModel
    {
        readonly IProductService _productService;
        public ScanPageViewModel(IProductService productService)
        {
            _productService = productService;
        }

        public ScanPageModel Model { get; set; } = new();

        public void AddToCart(Product product)
        {
            var existing = Model.CartProducts.FirstOrDefault(p => p.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Model.CartProducts.Add(new CartItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Barcode = product.Barcode,
                    SellingPrice = product.SellingPrice,
                    Quantity = 1
                });
            }
        }

        public async Task SearchByNameAsync(string searchText)
        {
            Model.FilteredProducts = await _productService.GetByBarcodeAsync(searchText);
        }

        public void RemoveFromCart(CartItem product)
        {
            Model.CartProducts.Remove(product);
        }

        public void RecalculateCart()
        {
            // สามารถเพิ่มเงื่อนไขคำนวณส่วนลดในอนาคตได้
        }
    }
}
