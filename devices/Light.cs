public class Light : ISmartDevice {

    public string Name => "Light";

    private bool _isOn;

    public bool IsOn
    {
        get => _isOn;
        set => _isOn = value;
    }


    public Light(SmartHomeController controller){
        controller.OnDayTimeChanged += HandleEventTime;
        controller.OnMotionDetected += HandleEventMotion;
    }
    
    public void ExecuteCommand(string command){
        _isOn = command switch
        {
            "on" => true,
            "off" => false,
            _ => _isOn
        };
    }

    public void HandleEventTime(string timeOfDay)
    {
        _isOn = timeOfDay switch
        {
            "day" => true,
            "night" => false,
            _ => _isOn
        };
    }

    public void HandleEventMotion()
    {
        _isOn = true;
    }

}
