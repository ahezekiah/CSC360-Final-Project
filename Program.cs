using System;

namespace CSC360_Final_Project
{
    // ADAPTER PATTERN
    // Category: Structural Pattern
    // Purpose: Allows two incompatible interfaces to work together.
    // Example: An old charger does not match the phone's expected charger interface,
    // so we use an adapter to connect them.

    // TARGET INTERFACE:
    // This is what the client expects to use.
    public interface IPhoneCharger
    {
        void ChargePhone();
    }

    // ADAPTEE:
    // This is the existing class with a different method name/interface.
    // We do not want to change this old class.
    public class OldCharger
    {
        public void ConnectOldCable()
        {
            Console.WriteLine("Charging with old charger.");
        }
    }

    // ADAPTER:
    // This class makes OldCharger fit the IPhoneCharger interface.
    public class ChargerAdapter : IPhoneCharger
    {
        private readonly OldCharger _oldCharger;

        public ChargerAdapter(OldCharger oldCharger)
        {
            _oldCharger = oldCharger;
        }

        public void ChargePhone()
        {
            // The adapter translates the expected method into the old method.
            _oldCharger.ConnectOldCable();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Adapter Pattern Demo");
            Console.WriteLine("--------------------");

            // Client has an old charger.
            OldCharger oldCharger = new OldCharger();

            // Client wraps the old charger inside an adapter.
            IPhoneCharger charger = new ChargerAdapter(oldCharger);

            // Client can now use the expected interface.
            charger.ChargePhone();

            Console.WriteLine();
            Console.WriteLine("Demo Explanation:");
            Console.WriteLine("Adapter is structural because it changes how classes connect.");
            Console.WriteLine("The old charger did not match the phone charger interface,");
            Console.WriteLine("so the adapter made it compatible without changing OldCharger.");

            Console.ReadLine();
        }
    }
}