using App_Pos_System.Models;
using App_Pos_System.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_Pos_System.Components.Pages.PosPage
{
    public partial class ScanPageModel : ObservableObject
    {
        [ObservableProperty]
        List<Product> filteredProducts = new();

        [ObservableProperty]
        List<CartItem> cartProducts = new();

        public decimal CartTotal => cartProducts.Sum(p => p.SellingPrice * p.Quantity);
    }
}
