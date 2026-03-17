namespace MedDeviceMonitor.Models;

public class HeartRateReading
{
    public DateTime Timestamp { get; init; }
    public int BPM { get; init; }

    public HeartRateStatus Status => BPM switch
    {
        < 60 => HeartRateStatus.Bradycardia,
        > 100 => HeartRateStatus.Tachycardia,
        _ => HeartRateStatus.Normal
    };
}