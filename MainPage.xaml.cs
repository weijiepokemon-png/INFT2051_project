using System.Collections.Generic;
using System.Runtime.InteropServices; //to import the list methods
namespace INFT2051;

using System.Diagnostics;
using Microsoft.Maui.Devices; //for the orientation feature

public partial class MainPage : ContentPage
{
    MVVM myDataHub; //declare the var as class lv n not constructor lv

    public MainPage()     // page constructor ------------------------------------------------------------------------------------------------------
    {
      

        //when main page created, create the true data
        InitializeComponent(); //look at the xaml n make it appear
        this.SizeChanged += OnPageSizeChanged;

        // Create the one single instance of your data hub
        myDataHub = new MVVM(); //make the class object to reference it, no static classes
        myDataHub.outsourcedData = new BlackCalandar(); // Load your data


        //connect file
        myDataHub.connectFile();
      
        this.BindingContext = myDataHub; //for the binding context, its only 1 slot. but the slot has access to everything here anyway

        //maybe have a if statement to prevent the app starting with no date object
        if (!File.Exists(myDataHub. filePath))
        {
           myDataHub .outsourcedData.addDay(DateTime.Now , DateTime.Now.TimeOfDay, "nil");
            Debug.WriteLine("no file existed. dropped a new day");

        }
        else
        {
     //load data from json into the mvvm
            myDataHub.outsourcedData = myDataHub.LoadProfileAsync();
            Debug.WriteLine(" file existed, loading data....");

        }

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






    // methods ===================================================================================

    //make new day
    private void makeNewDay(object? sender, EventArgs e)
    {
        //move to page to make new day object. send the mvvm object as binding context
        Navigation.PushAsync(new enterDayDetails(myDataHub));
    }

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


    // focus mode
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
