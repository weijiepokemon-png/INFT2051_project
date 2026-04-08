namespace INFT2051;

using System.Diagnostics;
using System.Text.Json;
using System.Xml;
using INFT2051;
using static System.Runtime.InteropServices.JavaScript.JSType;


public partial class enterDayDetails : ContentPage
{
    //var to hold user input, for sending
    public DateTime selectedDate;
    public TimeSpan selectedTime;
    public string selectedName;

    public MVVM thisModel; //rerference to mvvm

    public enterDayDetails(MVVM sharedHub) //this is lik constructor method when page is born
	{
        InitializeComponent(); // start everything
        this.BindingContext = sharedHub;

        thisModel = sharedHub;//make a reference to the mvvm for code here

        //this script will get the data from mainpage, use popasync to refer to that same page. pushasync will born a new object
    }


    private void confirmDate(object? sender, EventArgs e)
    {
        selectedDate = thisModel.newDateInput; //the mvvm has its own input to hold, this page will have a copy to send that, n take the results fromt the mvvm
        selectedTime = thisModel.newTimeInput;
        selectedName = thisModel.eventInput;
        //take the inputs n make new object by adding to list
        thisModel.outsourcedData.addDay(selectedDate, selectedTime,selectedName);
        //where thismodel is the reference to the mvvm, then outsourced data is the calandar


        //save data into json
        thisModel.SaveProfileAsync(thisModel.outsourcedData);
        

        // go back to main page AFTER sending data to object
        Navigation.PopAsync(); 


    }


    // cancel button
    private void backButton(object? sender, EventArgs e) 
    {
        Navigation.PopAsync();  //just go back, nothing else
    }

} //end of class