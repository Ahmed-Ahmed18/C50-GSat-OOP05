using C50_GSat_OOP02;
using C50_GSat_OOP04;
using C50_GSat_OOP05;

class Program
{
    static void Main(String[] args)
    {
        #region Part 01 — Theoretical Questions

        #region Object Copying

        // a) What happens when you assign one object variable to another object variable?
        // answer: That copy Address not object , same 2 objects refer to the same reference in class

        // b) Does assigning one object to another create a new object? Explain.
        // assigning one object to another copies the reference (address) not the actual object,
        // variables refer to the same object in memory

        // c) What is the difference between copying an object and copying its reference?
        // Copying an Object: Creates a new object in memory with the same data as the original object
        // Copying a Reference: Copies the reference (address) of the original object not the object itself

        #endregion

        #region Shallow Copy vs Deep Copy

        // a) What is a Shallow Copy ?
        // answer: A Shallow Copy creates a new object and copies all field values from the original object
        // reference-type fields share the same referenced objects

        // b) What is a Deep Copy?
        // A Deep Copy creates a completely independent copy of an object, including new copies of all referenced objects

        // c) What happens to reference-type members when a Shallow Copy is created?
        // Their references are copied , both objects point to the same referenced data

        // d) What happens to reference-type members when a Deep Copy is created?
        // New copies of the referenced objects are created, so each object has its own independent data

        // e) Give one situation where Deep Copy would be safer than Shallow Copy
        // When copying a student's record that contains a list of grades
        // Deep Copy ensures that changing the grades in the copied record does not affect the original student's record


        #endregion

        #region Static Members

        // a) What is a static field, and how is it different from an instance field?
        // Static Field: Belongs to the class itself and is shared among all objects of that class
        //  Instance Field: Belongs to a specific object, and each object has its own copy

        // b) What is a static method? Can a static method directly access instance members?
        // A Static Method belongs to the class rather than a specific object.
        // No, a static method cannot directly access instance members because it does not belong to a specific object. It can directly access static members

        // c) What is a static constructor, and when is it executed?
        // A Static Constructor is a special constructor used to initialize static members
        // It is executed automatically once, before the class is used for the first time

        // d) What happens to reference-type members when a Deep Copy is created?
        // New copies of the referenced objects are created, so each object has its own independent data

        // d) What is a static class? Can you create an object from a static class?
        // A Static Class is a class that contains only static members and cannot be instantiated.
        // No, you cannot create an object from a static class. All its members must be accessed using the class name.

        #endregion

        #region Extension Methods

        // a) What is an Extension Method?
        // An Extension Method is a static method that allows you to add new functionality to an existing class or type without modifying its original code or creating a derived class

        // b) What keyword must be used in the first parameter of an extension method?
        // The this keyword must be used before the first parameter to specify the type being extended

        // c) Where must an extension method be declared?
        // It must be declared inside a static class

        // d) What happens to reference-type members when a Deep Copy is created?
        // New copies of the referenced objects are created, so each object has its own independent data

        // d) Can an extension method access private members of the class it extends?
        // No, an extension method cannot directly access private members. It can only access public members of the extended class

        #endregion

        #region Partial Classes and Partial Methods

        // a) What is a Partial Class?
        // A Partial Class allows a class definition to be divided into multiple files using the partial keyword. All parts are combined into one class during compilation

        // b) Why would a developer split one class into multiple files?
        // To organize large classes, make the code easier to maintain
        // and allow multiple developers to work on different parts of the same class

        // c) What is a Partial Method?
        // A Partial Method is a method declared in one part of a partial class and optionally implemented in another part of the same class using the partial keyword

        // d) What happens if a declared partial method has no implementation?
        // If an eligible partial method has no implementation, the compiler removes its declaration and all calls to it during compilation. No error occurs


        #endregion
        #endregion

        #region Part 02 — Practical
        
        DeliveryUtilities.PrintSystemTitle();

        Console.WriteLine("Creating Shipments...");

        DeliveryAddress address = new DeliveryAddress(
            "Cairo",
            "Nasr City",
            10
        );

        StandardShipment shipment1 = new StandardShipment(
            "SH001",
            "Laptop",
            3,
            50,
            address
        );

        StandardShipment shipment2 = new StandardShipment(
            "SH002",
            "Mobile",
            2,
            40,
            address
        );

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------


        Console.WriteLine("REFERENCE ASSIGNMENT");

        Shipment shipment3 = shipment1;

        Console.WriteLine(ReferenceEquals(shipment1, shipment3));

        shipment3.Description = "Changed Laptop";

        Console.WriteLine(shipment1.Description);

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------

        Console.WriteLine("SHALLOW COPY");

        Shipment shallowCopy = shipment1.ShallowCopy();

        Console.WriteLine(ReferenceEquals(shipment1, shallowCopy));

        Console.WriteLine(
            ReferenceEquals(shipment1.Destination, shallowCopy.Destination)
        );

        shallowCopy.Destination.City = "Alexandria";

        Console.WriteLine(shipment1.Destination.City);
        
        DeliveryUtilities.PrintSeparator();


        //--------------------------------------------------------

        Console.WriteLine("DEEP COPY");

        Shipment deepCopy = shipment1.DeepCopy();

        Console.WriteLine(ReferenceEquals(shipment1, deepCopy));

        Console.WriteLine(
            ReferenceEquals(shipment1.Destination, deepCopy.Destination)
        );

        deepCopy.Destination.City = "Giza";

        Console.WriteLine(shipment1.Destination.City);

        Console.WriteLine(deepCopy.Destination.City);

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------

        Console.WriteLine("STATIC COUNTER");

        Console.WriteLine(Shipment.GetTotalShipmentsCreated());

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------


        Console.WriteLine("SHIPMENT EXTENSIONS");

        Console.WriteLine(shipment1.GetSummary());

        shipment1.UpdateTrackingStatus("Delivered");

        Console.WriteLine(shipment1.GetSummary());

        Console.WriteLine(shipment1.IsDelivered());

        Console.WriteLine(shipment2.IsDelivered());

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------

        Console.WriteLine("PARTIAL METHOD");

        shipment2.UpdateTrackingStatus("Out for Delivery");

        shipment2.UpdateTrackingStatus("Delivered");

        DeliveryUtilities.PrintSeparator();

        //--------------------------------------------------------


        Console.WriteLine("OBJECT COPYING");

        Shipment copiedShipment = shipment1.CopyShipment();

        Console.WriteLine(ReferenceEquals(shipment1, copiedShipment));
        

        DeliveryUtilities.PrintSeparator();



        Console.WriteLine($"Total Shipments: {Shipment.GetTotalShipmentsCreated()}");

        DeliveryUtilities.PrintSeparator();
        #endregion
    }
}