using System.Diagnostics;

namespace INFT2051;

public partial class editDay : ContentPage
{
    public MVVM thisModel;
    public BlackEvent specificEvent;

    public editDay(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;
        thisModel = sharedHub;

        //make default option
        thisModel.userSpecifiedDate = thisModel.outsourcedData.blackCalandar[0];
        thisModel.userSpecifiedEvent = thisModel.outsourcedData.blackCalandar[0].blackTimetable[0];
    }

    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void editButton(object? sender, EventArgs e)
    {
        specificEvent = thisModel.userSpecifiedEvent; //target the event object
        Navigation.PushAsync(new editDetails(thisModel)); //move to next page to input the data. popup box was not possible
    }

    private void killEvent(object? sender, EventArgs e)
    {
        //just like kill day code, check if amount in list is less than 1.
        if (thisModel.userSpecifiedDate.blackTimetable.Count <=1)
        {
            Debug.WriteLine("rejected killing event");
            feedbackKillingEvent.IsVisible = true; //toggle feedback
        }
        else
        {
            Debug.WriteLine("accepted killing event");
            specificEvent = thisModel.userSpecifiedEvent;
            thisModel.userSpecifiedDate.blackTimetable.Remove(specificEvent);

            thisModel.SaveProfileAsync(thisModel.outsourcedData);
            Navigation.PopAsync();
        }
    }

}//end of class