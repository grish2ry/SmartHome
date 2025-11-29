public class Heater : ISmartDevice {
    
    private int _minTemp = 10;

    public string Name => "Heater";

    private bool _isOn;

    public bool IsOn
    {
        get => _isOn;
        set => _isOn = value;
    }

    public Heater(SmartHomeController controller){
        controller.OnTemperatureChanged += HandleEvent;
    }

    public void ExecuteCommand(string command){
        _isOn = command switch
        {
            "on" => true,
            "off" => false,
            _ => _isOn
        };
    }

    public void HandleEvent(int temperature)
    {
        _isOn = temperature < _minTemp ? true : false;
    }

}