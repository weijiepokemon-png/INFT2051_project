namespace INFT2051;

public partial class deleteDay : ContentPage
{
    public MVVM thisModel;
    public BlackDay specificDate;


    public deleteDay(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;

        thisModel = sharedHub;
        thisModel.userSpecifiedDate = thisModel.outsourcedData.blackCalandar[0];

    }


    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void removeDay(object? sender, EventArgs e)
    {
        //use remove method to remove object from collection list, other items will shift accordingly
        specificDate = thisModel.userSpecifiedDate;
        thisModel.outsourcedData.blackCalandar.Remove(specificDate);


        thisModel.SaveProfileAsync(thisModel.outsourcedData);

        Navigation.PopAsync();
    }


    private void changeDate(object? sender, EventArgs e)
    {
        Navigation.PushAsync(new changeDate(thisModel));
    }
}//end of class