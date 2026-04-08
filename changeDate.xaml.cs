namespace INFT2051;

public partial class changeDate : ContentPage
{
    public MVVM thisModel;


    public changeDate(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;

        thisModel = sharedHub;
    }





    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }


    private void changed(object? sender, EventArgs e)
    {
        thisModel.userSpecifiedDate.date =  thisModel.newDateInput;

        thisModel.SaveProfileAsync(thisModel.outsourcedData);

        Navigation.PopAsync();
    }






















}