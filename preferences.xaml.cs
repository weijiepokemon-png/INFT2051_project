namespace INFT2051;

public partial class preferences : ContentPage
{
    public bool theme;

    public MVVM thisModel;
    public preferences(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;

        thisModel = sharedHub;
    }




    void OnSwitchToggled(object sender, ToggledEventArgs e)
    {
        // e.Value is the new boolean state
        theme = e.Value;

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



    private void saveTheme(object? sender, EventArgs e)
    {

        thisModel.outsourcedData.darkTheme = theme;

        //save data into json
        thisModel.SaveProfileAsync(thisModel.outsourcedData);


        // go back to main page AFTER sending data to object
        Navigation.PopAsync();


    }



    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();  
    }



}