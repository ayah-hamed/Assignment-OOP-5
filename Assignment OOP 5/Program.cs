

namespace Assignment_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 - Theoretical Questions

            #region Q1_Object_Copying

            // Q1) Object Copying

            // a) What happens when you assign one object variable to another object variable?
            // Only the reference is copied. Both variables point to the same object in memory.

            // b) Does assigning one object to another create a new object? Explain.
            // No. Assignment does not create a new object. It only creates a new reference to the existing object.
            // //No new memory is allocated for the object itself.

            // c) What is the difference between copying an object and copying its reference?
            // Copying the reference (assignment) means both variables refer to the same object.
            // Copying the object means a new object is created in memory, and the new variable
            // refers to that new object.

            #endregion


            #region Q2_Shallow_Copy_vs_Deep_Copy

            // Q2) Shallow Copy vs Deep Copy

            // a) What is a Shallow Copy?
            // A shallow copy creates a new object, but reference-type fields still point to
            // the same objects as in the original. Only the outer object is new.

            // b) What is a Deep Copy?
            // A deep copy creates a new object and also creates new copies of all
            // reference-type fields. The copy is fully independent from the original.

            // c) What happens to reference-type members when a Shallow Copy is created?
            // They are not duplicated. Both the original and the copy refer to the same
            // nested objects, so changes affect both.

            // d) What happens to reference-type members when a Deep Copy is created?
            // They are duplicated. The copy gets its own new instances of all nested
            // objects, so changes do not affect the original.

            // e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // When you need to change the copied object's nested data (for example, the
            // delivery address) without changing the original object, a deep copy is safer.

            #endregion


            #region Q3_Static_Members

            // Q3) Static Members

            // a) What is a static field, and how is it different from an instance field?
            // A static field belongs to the type itself and is shared by all instances.
            // An instance field belongs to each individual object, so every object has
            // its own separate copy.

            // b) What is a static method? Can a static method directly access instance members?
            // A static method belongs to the class and can be called without creating an
            // object. It cannot directly access instance members because it does not have
            // a 'this' reference. It can only use static members or instance members via
            // an object reference.

            // c) What is a static constructor, and when is it executed?
            // A static constructor has no parameters and runs automatically once per type,
            // before any instance is created or any static member is accessed. It is used
            // to initialize static fields and cannot be called directly.

            // d) What is a static class? Can you create an object from a static class?
            // A static class can contain only static members and cannot be instantiated.
            // You cannot create an object from a static class. It is used for utility
            // methods and shared data, like DeliveryUtilities.

            #endregion


            #region Q4_Extension_Methods

            // Q4) Extension Methods

            // a) What is an Extension Method?
            // An extension method is a static method that can be called as if it were an
            // instance method on an existing type. It lets you add new behavior to a type
            // without modifying its source code.

            // b) What keyword must be used in the first parameter of an extension method?
            // The 'this' keyword must be used in the first parameter, followed by the
            // type being extended.

            // c) Where must an extension method be declared?
            // Inside a static class, as a static method.

            // d) Can an extension method access private members of the class it extends?
            // No. An extension method can only access public (and internal, if in the
            // same project) members of the type. It cannot access private or protected
            // members.

            #endregion


            #region Q5_Partial_Classes_and_Partial_Methods

            // Q5) Partial Classes and Partial Methods

            // a) What is a Partial Class?
            // A partial class allows a single class to be split across multiple files
            // using the 'partial' keyword. The compiler combines all parts into one class.

            // b) Why would a developer split one class into multiple files?
            // To improve organization, separate concerns (for example, core logic vs.
            // tracking logic), and to work with auto-generated code in one file and
            // hand-written code in another.

            // c) What is a Partial Method?
            // A partial method is declared with the 'partial' keyword and no body in one
            // part of a partial class, and optionally implemented in another part. It can
            // only be called from inside the class.

            // d) What happens if a declared partial method has no implementation?
            // The compiler removes all calls to it. There is no runtime cost and no error.
            // This allows optional hooks that some projects can implement and others can
            // ignore.

            #endregion

            #endregion


            #region Assignment 3 - Practical

            #region Create Driver

            // This shows aggregation.
            Driver driver = new Driver(
                "D001",
                "Ahmed Mohamed",
                "01234567890");

            #endregion


            #region Create Delivery Center

            // Create the delivery center separately.
            DeliveryCenter center = new DeliveryCenter("Alexandria Delivery Center");

            // Assign the already created Driver to the center.
            center.Driver = driver;

            #endregion


            #region Create Delivery Addresses

            // Each shipment gets its own delivery address.
            DeliveryAddress standardAddress =
                new DeliveryAddress("Alexandria", "Main Street", 10);

            DeliveryAddress expressAddress =
                new DeliveryAddress("Cairo", "Tahrir Street", 25);

            DeliveryAddress internationalAddress =
                new DeliveryAddress("Berlin", "Alexanderplatz", 50);

            #endregion

            // updated OOP5
            #region Create Shipments

            // StandardShipment uses the base EstimatedCost calc.
            StandardShipment standardShipment =
                new StandardShipment(
                    "SH001",
                    "Laptop",
                    3m,
                    80m,
                    standardAddress);

            // ExpressShipment has an ExtraFee.
            ExpressShipment expressShipment =
                new ExpressShipment(
                    "SH002",
                    "Mobile Phone",
                    2m,
                    60m,
                    expressAddress,
                    30m);

            // InternationalShipment has a destination country and CustomsFee.
            InternationalShipment internationalShipment =
                new InternationalShipment(
                    "SH003",
                    "Television",
                    8m,
                    120m,
                    internationalAddress,
                    "Germany",
                    100m);

            #endregion
           

            #region Add Shipments to Delivery Center

            // Add the 3 diff shipment objects to the DeliveryCenter.
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            #endregion


            #region Print All Shipments

            Console.WriteLine("\n===== Delivery Center =====");

            // Print the driver assigned to this delivery center.
            center.Driver.PrintDriver();

            Console.WriteLine("\n------------------------------");

            // Print all shipment objects stored in the center.
            center.PrintAllShipments();

            #endregion

            #region Print Using DeliveryHelper

            Console.WriteLine("\n===== Printing Using DeliveryHelper =====");

            // Dynamic binding selects the correct overridden PrintShipment method.
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            #endregion


            #region Demonstrate UpdateWeight Overloading

            Console.WriteLine("\n===== Updating Weight =====");

            // Print the original weight before changing it.
            Console.WriteLine($"Original Weight: {standardShipment.Weight} KG");

            // overloading
            // Updates the shipment weight directly.
            standardShipment.UpdateWeight(5m);

            Console.WriteLine($"Updated Weight: {standardShipment.Weight} KG");

            // Adds packing weight to the shipment weight.
            standardShipment.UpdateWeight(5m, 0.5m);

            Console.WriteLine(
                $"Updated Weight After Packing: {standardShipment.Weight} KG");

            #endregion


            #region Print Mixed Shipment Array

            Console.WriteLine("\n===== Printing Using Shipment[] =====");

            // The array has the parent type Shipment but stores different child object types.
            Shipment[] shipments =
            {
              standardShipment, expressShipment, internationalShipment};

            // Each object runs its own overridden PrintShipment method.
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
            }

            #endregion


            #region Demonstrate Sealed Class and Sealed Method

            Console.WriteLine("\n===== Sealed Class and Sealed Method =====");

            // CompletedShipment  sealed.
            // no other class can inherit from CompletedShipment.
            CompletedShipment completedShipment =
                new CompletedShipment(
                    "SH004",
                    "Completed Package",
                    1m,
                    50m,
                    new DeliveryAddress("Alexandria", "Sea Road", 15));

            completedShipment.PrintShipment();


            // PriorityInternationalShipment overrides GenerateCustomsReport()
            // and seals that method, so child classes cannot override it again.
            PriorityInternationalShipment priorityShipment =
                new PriorityInternationalShipment(
                    "SH005",
                    "Priority Documents",
                    1m,
                    100m,
                    new DeliveryAddress("Cairo", "Airport Road", 7),
                    "France",
                    75m);

            priorityShipment.GenerateCustomsReport();

            #endregion

            #endregion

            #region Assignemt 4 - Practical

            #region Print Tracking Using ITrackable

            Console.WriteLine("\n===== Tracking Status (ITrackable) =====");

            // use DeliveryCenter method that accepts ITrackable
            center.PrintShipment(standardShipment);
            center.PrintShipment(expressShipment);
            center.PrintShipment(internationalShipment);

            #endregion


            #region Print Insurance Using IInsurable

            Console.WriteLine("\n===== Insurance (IInsurable) =====");

            // use DeliveryCenter method that accepts IInsurable
            center.PrintInsurance(standardShipment);
            center.PrintInsurance(expressShipment);
            center.PrintInsurance(internationalShipment);

            #endregion


            #region Print Tracking Statuses From DeliveryCenter

            Console.WriteLine("\n===== PrintTrackingStatuses via DeliveryCenter =====");

            // loops through all shipments and prints their tracking status
            center.PrintTrackingStatuses();

            #endregion


            #region Demonstrate ITrackable Array

            Console.WriteLine("\n===== ITrackable[] Array =====");

            // store shipments as ITrackable references
            ITrackable[] trackableShipments =
            {standardShipment,expressShipment,internationalShipment};

            // each object runs its own GetTrackingStatus()
            for (int i = 0; i < trackableShipments.Length; i++)
            {
                Console.WriteLine(trackableShipments[i].GetTrackingStatus());
            }

            #endregion


            #region Demonstrate IInsurable Array

            Console.WriteLine("\n===== IInsurable[] Array =====");

            // store shipments as IInsurable references
            IInsurable[] insurableShipments =
            {standardShipment,expressShipment,internationalShipment};

            // each object runs its own CalculateInsurance()
            for (int i = 0; i < insurableShipments.Length; i++)
            {
                Console.WriteLine(
                    $"Insurance : {insurableShipments[i].CalculateInsurance():F2} EGP");
            }

            #endregion


            #region Interface Polymorphism Success Message

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");

            #endregion

            #endregion


            #region Assignment 5 - Practical

            #region Set Initial Tracking Status

        
            // Sets an initial tracking status for each shipment.
            // UpdateTrackingStatus >> demonstrates the partial method.
            standardShipment.UpdateTrackingStatus("In Transit");

            expressShipment.UpdateTrackingStatus("Out For Delivery");

            internationalShipment.UpdateTrackingStatus("Delivered");

            #endregion


            #region Static Utilities

            // Uses the static utility class instead of repeating
            // separator and title WL
            DeliveryUtilities.PrintSystemTitle();

            #endregion

            #region Static Shipment Counter

            // Calls static method using the class name.
            // No Shipment object is needed to access this method.
            Console.WriteLine(
                $"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            #endregion

            #region Object Reference Assignment
            // This does not create a new Shipment object.
            // Both variables refers to same standardShipment object.
            Shipment assignedShipment = standardShipment;

            Console.WriteLine(
                $"Original Shipment : {standardShipment.TrackingCode}");

            Console.WriteLine(
                $"Assigned Shipment : {assignedShipment.TrackingCode}");

            // ReferenceEquals returns true because both variables point to the same object in memory.
            Console.WriteLine(
                $"Same Object : {ReferenceEquals(standardShipment, assignedShipment)}");

            #endregion

            #region Actual Object Copy

            // CopyShipment creates a new outer Shipment object.
            Shipment copiedShipment = standardShipment.CopyShipment();

            Console.WriteLine(
                $"Original Shipment : {standardShipment.TrackingCode}");

            Console.WriteLine(
                $"Copied Shipment : {copiedShipment.TrackingCode}");

            // ReferenceEquals returns false because CopyShipment creates a separate Shipment object.
            Console.WriteLine(
                $"Same Object : {ReferenceEquals(standardShipment, copiedShipment)}");

            #endregion

            #region Shallow Copy
            // Creates a new Shipment object, but both shipments share same DeliveryAddress object.
            Shipment shallowShipment = standardShipment.ShallowCopy();

            Console.WriteLine(
                $"Original Shipment Address : {standardShipment.Destination.City}");

            Console.WriteLine(
                $"Copied Shipment Address : {shallowShipment.Destination.City}");

            // Change address through the copied shipment.
            Console.WriteLine("\nChanging copied shipment address...");

            shallowShipment.Destination.City = "Giza";

            Console.WriteLine(
                $"Original Shipment Address : {standardShipment.Destination.City}");

            Console.WriteLine(
                $"Copied Shipment Address : {shallowShipment.Destination.City}");

            // True means both shipments still reference the same address obj.
            Console.WriteLine(
                $"Same DeliveryAddress Object : " +
                $"{ReferenceEquals(standardShipment.Destination, shallowShipment.Destination)}");

            #endregion

            #region Deep Copy
            // Reset the original address after the shallow-copy demonstration.
            standardShipment.Destination.City = "Alexandria";

            // DeepCopy creates a new Shipment object and a new independent DeliveryAddress object.
            Shipment deepShipment = standardShipment.DeepCopy();

            Console.WriteLine(
                $"Original Shipment Address : {standardShipment.Destination.City}");

            Console.WriteLine(
                $"Copied Shipment Address : {deepShipment.Destination.City}");

            // Change only the address that belongs to the deep copy.
            Console.WriteLine("\nChanging copied shipment address...");

            deepShipment.Destination.City = "Giza";

            Console.WriteLine(
                $"Original Shipment Address : {standardShipment.Destination.City}");

            Console.WriteLine(
                $"Copied Shipment Address : {deepShipment.Destination.City}");

            // False means each shipment has its own DeliveryAddress object.
            Console.WriteLine(
                $"Same DeliveryAddress Object : " +
                $"{ReferenceEquals(standardShipment.Destination, deepShipment.Destination)}");

            #endregion

            #region Extension Methods
            // GetSummary is an extension method that returns
            // tracking code, shipment type, weight, and tracking status.
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());

            Console.WriteLine();

            // IsDelivered is an extension method.
            // returns true only when the status is Delivered.
            Console.WriteLine(
                $"{standardShipment.TrackingCode} Is Delivered : " +
                $"{standardShipment.IsDelivered()}");

            Console.WriteLine(
                $"{internationalShipment.TrackingCode} Is Delivered : " +
                $"{internationalShipment.IsDelivered()}");

            #endregion

            #region Partial Method Demonstration
            // Updating the tracking status calls OnTrackingStatusChanged().
            // The partial method prints the change message.
            internationalShipment.UpdateTrackingStatus("Delivered");

            #endregion

            #region Assignment 05 Completed

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Assignment 05 Completed");

            DeliveryUtilities.PrintSeparator();

            #endregion

            #endregion


        }
    }

}