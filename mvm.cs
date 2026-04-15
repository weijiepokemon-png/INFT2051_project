using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;
using INFT2051;
using System.Text.Json;
using System.Diagnostics; // Add this at the top of your file


public class MVVM : INotifyPropertyChanged
{
    private BlackCalandar applicationUser; //declare the object. this is the true data
    //the below public property is how xaml gets it. called the public property


    // The public property the UI binds to
    public BlackCalandar outsourcedData //this will take the true data n share it with the other scripts
    {
        get => applicationUser;
        set
        {
            if (applicationUser != value)
            {
                applicationUser = value;
                OnPropertyChanged();    // Manually tell the UI this changed
            }
        }
    }

    // collect the date input ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    private DateTime newDate;
    public DateTime newDateInput
    {

        get => newDate;
        set
        {
            if (newDate != value)
            {
                newDate = value;
                OnPropertyChanged();
            }
        }
    }

    //collect time input ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    private TimeSpan newTime;
    public TimeSpan newTimeInput
    {
        get => newTime;
        set
        {
            if (newTime != value)
            {
                newTime = value;
                OnPropertyChanged();
            }
        }
    }

    //collect event input ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
    private string singleEvent;
    public string eventInput
    {
        get => singleEvent;
        set
        {
            if (singleEvent != value)
            {
                singleEvent = value;
                OnPropertyChanged();
            }
        }
    }



    private BlackDay specificDate;
    public BlackDay userSpecifiedDate
    {
        get => specificDate;
        set
        {
            if (specificDate != value)
            {
                specificDate = value;
                OnPropertyChanged();
            }
        }
    }

    private BlackEvent specificEvent;
    public BlackEvent userSpecifiedEvent
    {
        get => specificEvent;
        set
        {
            if (specificEvent != value)
            {
                specificEvent = value;
                OnPropertyChanged();
            }
        }
    }

    private bool theme; //currently unused
    public bool userPicked
    {
        get => theme;
        set
        {
            if (theme != value)
            {
                theme = value;
                OnPropertyChanged();
            }
        }
    }



    public MVVM() //constructor when this object created
    {
        // Initialize the date so the Label has something to show on load
        newDateInput = DateTime.Today; //set date to today so it wont run a default 
        newTimeInput = DateTime.Now.TimeOfDay;
        eventInput = "NIL";





    }



    // Standard boilerplate code to make UI updates work. NEED NOT TOUCH THIS ====================================
    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    //  moved the data saver to mvvm=================================================================================
    // the mvvm will do json data saving as well
    
    //file connection
    public string fileName { get; set; } //the name of the file in the program
    public string filePath { get; set; } //how we target the file

    public string jsonString { get; set; } //var to hold converted object to json
    public string decryptedString { get; set; } //var to hold json converted back to object
    public BlackCalandar loadedData { get; set; } //object to give, as that type


    //connect file 
    public void connectFile()

    {
        // make file n connect it
        fileName = "SAVED_DATA.json";
        filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);
        //maybe have a if statement to prevent the app starting with no date object
        if (!File.Exists(filePath))
        {
            Debug.WriteLine("no file existed. dropped a new day");

            outsourcedData.addDay(DateTime.Now, DateTime.Now.TimeOfDay, "nil");

            //if no json file, dies here,file not found excetion
            SaveProfileAsync(outsourcedData); //write inside first
            outsourcedData = LoadProfileAsync(); // then load


        }
        else
        {
            //load data from json into the mvvm
            outsourcedData = LoadProfileAsync();
            Debug.WriteLine($"found a file at: {filePath}");
            Debug.WriteLine(" file existed, loading data....");

        }
    }


    //load data
    public BlackCalandar LoadProfileAsync()
    {

        //pull json n decrypt it
        decryptedString = File.ReadAllText(filePath);
        Debug.WriteLine($"THE LOADED DATA IS LIKE: {decryptedString}");


        loadedData = JsonSerializer.Deserialize<BlackCalandar>(decryptedString);
        return loadedData;

        //this method returns the oop object, so must link it back in mvvm
    }



    //save data
    public void SaveProfileAsync(BlackCalandar profile)
    {


        // Serialize the object to a JSON string. 'WriteIndented' makes the JSON readable for humans
        var options = new JsonSerializerOptions { WriteIndented = true };
        jsonString = JsonSerializer.Serialize(profile, options);

        // Write the string to the file
        File.WriteAllText(filePath, jsonString); //THIS CODE IS ACTUALLY WORKING, ITS WRITING



    }

    


}// end of class