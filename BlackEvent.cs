using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace INFT2051;


public class BlackEvent
{
    //attributes
    [JsonPropertyName("JSON-event")]
    public string blackDescription { get; set; }

    [JsonPropertyName("JSON-time")]
 public TimeSpan blackTime { get; set; }


    public BlackEvent() { } //for the sake of json

    // the real class constructor
    public BlackEvent(string newEvent, TimeSpan newTime)
    {
        this.blackDescription = newEvent;
        this.blackTime = newTime;
    }




} //end of class

