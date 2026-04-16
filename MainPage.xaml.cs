using System.Collections.Generic;  //to import the list methods
using System.Runtime.InteropServices; 
using System.Diagnostics;
using Microsoft.Maui.Devices; //for the orientation feature

namespace INFT2051;

public partial class MainPage : ContentPage
{
    MVVM myDataHub; //declare the var as class lv n not constructor lv

    public MainPage() // page constructor 
    {
        //when main page created, create the true data
        InitializeComponent(); //look at the xaml n make it appear
        this.SizeChanged += OnPageSizeChanged; // 'subscribe' to the functionality to make screen orientation

        // Create the one single instance of the data hub
        myDataHub = new MVVM(); //make the class object to reference it, no static classes
        myDataHub.outsourcedData = new BlackCalandar(); // Load  data
        myDataHub.connectFile();  //connect file for json storage

        this.BindingContext = myDataHub; //for the binding context, its only 1 slot. but the slot has access to everything here anyway

        //check json for theme, load accordingly. load theme here
        if (myDataHub.outsourcedData.darkTheme)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }

    protected override void OnAppearing() //dont touch
    {
        base.OnAppearing();
        myDataHub.outsourcedData = myDataHub.LoadProfileAsync();
        //DeviceDisplay.Current.MainDisplayInfoChanged += OnDisplayInfoChanged;
    }

    //make new day
    private void makeNewDay(object? sender, EventArgs e)
    {
        //move to page to make new day object. send the mvvm object as binding context
        Navigation.PushAsync(new enterDayDetails(myDataHub));
    }

    //make new event, just the button to move to the page
    private void makeNewEvent(object? sender, EventArgs e)
    {
        //move to page to make new day object. send the mvvm object as binding context
        Navigation.PushAsync(new newEvent(myDataHub));
    }
    private void kill_day(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new deleteDay(myDataHub));
    }

    private void edit_day(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new editDay(myDataHub));
    }
    private void preferences(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new preferences(myDataHub));
    }

    // focus mode, when user rotate on this screen only
    private void OnPageSizeChanged(object sender, EventArgs e)
    {
        // Check the actual rendered dimensions
        if (this.Width > 0 && this.Height > 0)
        {
            if (this.Width > this.Height)
            {
                System.Diagnostics.Debug.WriteLine("Landscape detected!");
                Navigation.PushAsync(new focus());
            }
        }
    }

} //end of class