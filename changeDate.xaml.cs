namespace INFT2051;

public partial class changeDate : ContentPage
{
    public MVVM thisModel;

    public changeDate(MVVM sharedHub)
	{
		InitializeComponent(); //when born, the usual connection to the mvvm as its passed around
        this.BindingContext = sharedHub;
        thisModel = sharedHub;
    }

    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void changed(object? sender, EventArgs e)
    {
        thisModel.userSpecifiedDate.date =  thisModel.newDateInput; //take the date object from the previous page, change the date data

        thisModel.SaveProfileAsync(thisModel.outsourcedData); //save data and go back
        Navigation.PopAsync();
    }

} //end of class