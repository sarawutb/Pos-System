using CommunityToolkit.Mvvm.ComponentModel;

namespace App_Pos_System.ViewModels
{
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        public bool isBusy;
    }
}
