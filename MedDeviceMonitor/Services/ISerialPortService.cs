namespace MedDeviceMonitor.Services;

public interface ISerialPortService
{
    bool IsConnected { get; }
    event EventHandler<int> BPMReceived;
    
    void Connect(string portName);
    void Disconnect();
}