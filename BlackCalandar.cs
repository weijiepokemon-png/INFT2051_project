using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui.Controls;

namespace INFT2051;

public class BlackCalandar{

    [JsonPropertyName("JSON-calandar")] // these are the json property names
    public ObservableCollection<BlackDay> blackCalandar { get; set; } = new ObservableCollection<BlackDay>();   //new c# style observable collection

    public BlackCalandar() { } //for the sake json

    [JsonPropertyName("JSON-theme")]
    public bool darkTheme { get; set; } //black calandar will hold it since its under the json

    
    // add a day with single event
    public  void addDay(DateTime newDate, TimeSpan firstActivityTime, string firstActivityName)
    {
        //when adding day, use the parameter to give constructor
        blackCalandar.Add(new BlackDay(newDate, firstActivityTime, firstActivityName));
    }

    // add event
    public void AddEvent(BlackDay specificDate, TimeSpan time, string name)
    {
        BlackDay theDate = specificDate; // have a var to hold the date object
        theDate.newEvent(time,name); // call that object's method
    }
   
}//end of class