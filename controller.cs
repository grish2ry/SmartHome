using System.Dynamic;

public class SmartHomeController {
    public event Action<string> OnDayTimeChanged;
    
    public event Action<int> OnTemperatureChanged;

    public event Action OnMotionDetected;

    private List<ISmartDevice> devices;

    private EventLogger logger;

    public SmartHomeController() {
        devices = new List<ISmartDevice>();
        logger = new EventLogger(this, devices);
    }

    public void RegisterDevice(ISmartDevice device) {

        if(device == null)
            throw new ArgumentNullException("Устройство не найдено");

        if(devices.Any(b => b.Name == device.Name))
            throw new ArgumentException($"Устройство с именем {device?.Name} уже зарегистрировано");

        devices?.Add(device);   
    }

    public void ChangeDayTime(string timeOfDay)
    {
        var valideTimes = new[] { "day", "night" };
        if (!valideTimes.Contains(timeOfDay))
            throw new ArgumentException($"Недопустимое время суток: {timeOfDay}");

        OnDayTimeChanged?.Invoke(timeOfDay);
    }

    public void ChangeTemperature(int temperature)
    {
        OnTemperatureChanged?.Invoke(temperature);
    }

    public void DetectMotion()
    {
        OnMotionDetected?.Invoke();
    }

    public void TriggerDevice(string deviceName, string command)
    {
        var valideCommands = new[] { "on", "off" };
        var device = devices.FirstOrDefault(b => b.Name == deviceName);

        if (!valideCommands.Contains(command))
            throw new ArgumentException($"Недопустимая команда: {command}");

        device?.ExecuteCommand(command);
    }

    public void ShowLog()
    {
        logger.ShowLog();
    }
}





