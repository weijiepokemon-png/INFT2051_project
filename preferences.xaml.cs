namespace INFT2051;

public partial class preferences : ContentPage
{
    public bool theme;
    public MVVM thisModel; //connect to mvvvm

    public preferences(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;
        thisModel = sharedHub;
    }

    // switch input when flicked
    void OnSwitchToggled(object sender, ToggledEventArgs e)
    {
        theme = e.Value; // e.Value is the new boolean state

        //if statement to change activate theme
        if (theme)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }


    // ok button
    private void saveTheme(object? sender, EventArgs e)
    {
        thisModel.outsourcedData.darkTheme = theme;
        thisModel.SaveProfileAsync(thisModel.outsourcedData);   //save data into json
        Navigation.PopAsync(); // go back to main page AFTER sending data to object
    }

    //back button
    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();  
    }

} //end of class