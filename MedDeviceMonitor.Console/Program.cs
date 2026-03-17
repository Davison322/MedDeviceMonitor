using System.IO.Ports;

var port = new SerialPort("COM3", 9600);

port.DataReceived += (sender, e) =>
{
    string data = port.ReadLine();
    Console.WriteLine($"BPM: {data.Trim()}");
};

port.Open();
Console.WriteLine("Connected. Recieving data.");
Console.ReadKey();

port.Close();