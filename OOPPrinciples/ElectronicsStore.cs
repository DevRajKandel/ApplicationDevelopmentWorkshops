using OOPPrinciples;

public class ElectronicsStore
{
    // TODO: List<ElectronicDevice> devices
    public List<ElectronicDevice> devices=new List<ElectronicDevice>();
    // AddDevice(ElectronicDevice device)
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Added device successfully");
    }
    // RemoveDevice(ElectronicDevice device)
    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Deleted device successfully");
    }
    // ShowAllDeviceDetails() — call ShowInfo() for each;

    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("Attempting to show all devices");
        foreach(ElectronicDevice a in devices)
        {
            a.ShowInfo();
        }
    }

    //   downcast and call child-specific methods too (Laptop / Smartphone)
    public void speicialinfo()
    {
        Console.WriteLine("Show the Special Details of the devices through downcasting if possible");


        foreach(ElectronicDevice a in devices)
        {
            if (a is Laptop lap1)
            {
               lap1.TurnOnBattery(); 
            }

            else
            {
                if(a is Smartphone smart)
                {
                  smart.EnableCamera();
                }
            }


        }
    }

}
