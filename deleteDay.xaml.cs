using System.Diagnostics;

namespace INFT2051;

public partial class deleteDay : ContentPage
{
    public MVVM thisModel; //reference mvvm
    public BlackDay specificDate; //hold user input

    public deleteDay(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;
        thisModel = sharedHub;

        thisModel.userSpecifiedDate = thisModel.outsourcedData.blackCalandar[0]; //default option
    }

    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void removeDay(object? sender, EventArgs e)
    {
        //use an if else to check if amount of days is 1. prevent the deletion if only 1 day
        if(thisModel.outsourcedData.blackCalandar.Count <= 1)
        {
            //if not enough , dont do it
            Debug.WriteLine("there is 1 or less day in calandar, deletion rejected");
            feedbackKillingDay.IsVisible = true; //make the feedback visible, it is invisible by default
        }
        else
        {
            // there is at least 1, proceed
            Debug.WriteLine("more than 1 day in calandar, removing day");

            //use remove method to remove object from collection list, other items will shift accordingly
            specificDate = thisModel.userSpecifiedDate; //set user input to this script's reference point
            thisModel.outsourcedData.blackCalandar.Remove(specificDate);

            thisModel.SaveProfileAsync(thisModel.outsourcedData);
            Navigation.PopAsync();
        }
    }

    //on selecting that date, can change the date attribute
    private void changeDate(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new changeDate(thisModel));
    }
}//end of class