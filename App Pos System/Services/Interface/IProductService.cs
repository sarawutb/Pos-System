using App_Pos_System.Components.Pages.PosPage.ScanPage;
using App_Pos_System.Models;

namespace App_Pos_System.Services.Interface
{
    public interface IProductService
    {
        Task<List<Product>> GetByBarcodeAsync(string barcode);
    }

}
