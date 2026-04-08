namespace INFT2051;

public partial class editDetails : ContentPage
{
    public MVVM thisModel;
    public TimeSpan selectedTime;
    public string selectedName;
    public BlackEvent specificEvent;
    public BlackDay specificDate;



    public editDetails(MVVM sharedHub)
	{
		InitializeComponent();
        this.BindingContext = sharedHub;

        thisModel = sharedHub;

  
    }


    private void backButton(object? sender, EventArgs e)
    {
        Navigation.PopAsync();
    }




    private void confirmEvent(object? sender, EventArgs e)
    {
      //connect inputs to here
        specificEvent = thisModel.userSpecifiedEvent;
        selectedTime = thisModel.newTimeInput;
        selectedName = thisModel.eventInput;
        specificDate = thisModel.userSpecifiedDate;

        //edit the event object
        specificDate. editEvent(specificEvent,selectedTime,selectedName);



        thisModel.SaveProfileAsync(thisModel.outsourcedData);
        


        Navigation.PopAsync();



    }
















}