using System;
using System.Collections.Generic;

class EventLogger
{
    private List<string> _log;

    private List<ISmartDevice> _devices;

    private DateTime _currentTime;

    public EventLogger(SmartHomeController controller, List<ISmartDevice> devices){
        _log = new List<string>();
        _devices = devices ?? new List<ISmartDevice>();
        controller.OnDayTimeChanged += HandleEventTime;
        controller.OnTemperatureChanged += HandleEventTemperature;
        controller.OnMotionDetected += HandleEventMotion;
    }

    public void HandleEventTime(string timeOfDay)
    {
        _log.Add($"{DateTime.Now} - DayTimeChanged : {timeOfDay}");

        var light = _devices.FirstOrDefault(b => b.Name == "Light");

        if(light != null)
            _log.Add($"{DateTime.Now} - Light : {light.IsOn}");
    }

    public void HandleEventTemperature(int temperature)
    {
        var cond = _devices.FirstOrDefault(b => b.Name == "AirConditioner");
        var heater = _devices.FirstOrDefault(b => b.Name == "Heater");

        _log.Add($"{DateTime.Now} - TemperatureChanged : {temperature}");

        if(cond != null)
            _log.Add($"{DateTime.Now} - AirConditioner : {cond.IsOn}");

        if(heater != null)
            _log.Add($"{DateTime.Now} - Heater : {heater.IsOn}");
    }

    public void HandleEventMotion()
    {
        _log.Add($"{DateTime.Now} - MotionDetected");

        var light = _devices.FirstOrDefault(b => b.Name == "Light");

        if(light != null)
            _log.Add($"{DateTime.Now} - Light : {light.IsOn}");
    }

    public void Log(string message){
        _log.Add(message);
    }

    public void ShowLog(){
        foreach(string line in _log){
            Console.WriteLine(line);
        }
    }

}