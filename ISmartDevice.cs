public interface ISmartDevice
{
    string Name { get; }
    bool IsOn { get; set; }
    void ExecuteCommand(string command);
}

