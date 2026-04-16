namespace INFT2051;

using System.Diagnostics;
using System.Text.Json;
using System.Xml;
using INFT2051;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class newEvent : ContentPage
{
    public MVVM thisModel; //connect to mvvm
    public TimeSpan selectedTime; //hold user input
    public string selectedName;
    public BlackDay specificDate;

    public newEvent(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;
        thisModel = sharedHub;

        //set a default when only this page loads
        thisModel.userSpecifiedDate = thisModel.outsourcedData.blackCalandar[0];
    }

    private void confirmEvent(object? sender, EventArgs e)
    {
        specificDate = thisModel.userSpecifiedDate; //connect user input to this
        selectedTime = thisModel.newTimeInput;
        selectedName = thisModel.eventInput;

        thisModel.outsourcedData.AddEvent(specificDate, selectedTime, selectedName); //throw into the method
        thisModel.SaveProfileAsync(thisModel.outsourcedData); //save the data after every time the data is changed
        Navigation.PopAsync(); //return to screen
    }

    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync(); // apple device do not have a back button lik android
    }

}//end of class