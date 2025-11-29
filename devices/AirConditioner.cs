public class  AirConditioner : ISmartDevice {
    public string Name => "AirConditioner";
    private int _minTemp = 18;

    private int _maxTemp = 25;

    private bool _isOn;

    public bool IsOn
    {
        get => _isOn;
        set => _isOn = value;
    }


    public AirConditioner(SmartHomeController controller){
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
        _isOn = temperature switch
        {
            _ when temperature >= _maxTemp => true,
            _ when temperature <= _minTemp => false,
            _ => _isOn
        };
    }
}