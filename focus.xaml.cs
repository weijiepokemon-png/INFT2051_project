// using Microsoft.UI.Xaml.Controls;

namespace INFT2051;

public partial class focus : ContentPage
{
    DisplayOrientation orientation = DeviceDisplay.Current.MainDisplayInfo.Orientation;

    public focus()
	{
		InitializeComponent();
        this.SizeChanged += OnPageSizeChanged; // subscribe to the page size
    }

    //when back to portrait
    private void OnPageSizeChanged(object sender, EventArgs e)
    {
        // Check the actual rendered dimensions
        if (this.Width > 0 && this.Height > 0)
        {
            if (this.Width < this.Height)
            {
                System.Diagnostics.Debug.WriteLine("return to normal");
                Navigation.PopAsync();
            }
        }
    }

} // end of class