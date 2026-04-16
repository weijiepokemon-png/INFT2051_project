using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json.Serialization;

namespace INFT2051;

public class BlackDay
{

    [JsonPropertyName("JSON-timetable")]
    public ObservableCollection<BlackEvent> blackTimetable { get; set; } = new ObservableCollection<BlackEvent>();  //new c# style observable collection

    [JsonPropertyName("JSON-date")]
    public DateTime date { get; set; }

    // the real class constructor
    public BlackDay(DateTime newDate, TimeSpan firstActivityTime, string firstActivityName)
    {
        //make a new day with an event n time
        this.date = newDate; 

        //add the first event, required
        this.blackTimetable.Add(new BlackEvent(firstActivityName, firstActivityTime)); //call event constructor
    }

    public BlackDay() { }// this is empty for the sake of json

    public BlackEvent getSpecificEvent(int i) //currently useless or unused
    {
        return this.blackTimetable[i];   
    }

    public void newEvent(TimeSpan time, string name) // create a new event
    {
        blackTimetable.Add(new BlackEvent(name, time));
    }


    public void editEvent(BlackEvent specificEvent, TimeSpan time, string name)
    {
        //link the parameter to a variable
        BlackEvent theEvent = specificEvent;
        
        //use that variable's attributes
        theEvent.blackDescription = name;
        theEvent.blackTime = time;
    }

}//end of class