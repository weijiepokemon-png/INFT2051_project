namespace INFT2051;

using System.Diagnostics;
using System.Text.Json;
using System.Xml;
using INFT2051;
using static System.Runtime.InteropServices.JavaScript.JSType;

public partial class newEvent : ContentPage
{
    
    public TimeSpan selectedTime;
    public string selectedName;
    public MVVM thisModel;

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
        specificDate = thisModel.userSpecifiedDate; 

        selectedTime = thisModel.newTimeInput;
        selectedName = thisModel.eventInput;

        thisModel.outsourcedData.AddEvent(specificDate, selectedTime, selectedName);


        thisModel.SaveProfileAsync(thisModel.outsourcedData);


        Navigation.PopAsync();


    }


    
    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync(); 
    }





















}//end of class