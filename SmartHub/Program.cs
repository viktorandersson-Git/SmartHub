namespace SmartHub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var smart = new SmartLight("Entry Light");
            var smart2 = new SmartThermostat("Outside");
            smart.ShowInfo();
            smart2.ShowInfo();
        }
    }
}
