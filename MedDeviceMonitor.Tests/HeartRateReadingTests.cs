using MedDeviceMonitor.Models;

namespace MedDeviceMonitor.Tests;

public class HeartRateReadingTests
{
    [Test]
    public void BPM_45_ShouldBe_Bradycardia()
    {
        var reading = new HeartRateReading { BPM = 45, Timestamp = DateTime.Now };
        
        Assert.That(reading.Status, Is.EqualTo(HeartRateStatus.Bradycardia));
    }

    [Test]
    public void BPM_87_ShouldBe_Normal()
    {
        var reading = new HeartRateReading { BPM = 87, Timestamp = DateTime.Now };
        
        Assert.That(reading.Status, Is.EqualTo(HeartRateStatus.Normal));
    }

    [Test]
    public void BPM_120_ShouldBe_Tachycardia()
    {
        var reading = new HeartRateReading { BPM = 120, Timestamp = DateTime.Now };
        
        Assert.That(reading.Status, Is.EqualTo(HeartRateStatus.Tachycardia));
    }
    
    [TestCase(59, HeartRateStatus.Bradycardia)]
    [TestCase(60, HeartRateStatus.Normal)]
    [TestCase(100, HeartRateStatus.Normal)]
    [TestCase(101, HeartRateStatus.Tachycardia)]
    public void BPM_BorderValues_ShouldReturn_CorrectStatus(int bpm, HeartRateStatus expected)
    {
        var reading = new HeartRateReading { BPM = bpm, Timestamp = DateTime.Now };

        Assert.That(reading.Status, Is.EqualTo(expected));
    }
}
