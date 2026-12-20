/*
Part 01 - Theoretical Questions

01. Copying a struct and a class

a) Copy a DeliveryAddress variable into another variable and modify the copy.
   What happens to the original address?
   Nothing happens to the original address, it keeps its old values. Since
   DeliveryAddress is a struct (a value type), copying it creates a separate
   copy of the data in memory, so changing the copy does not affect the original.

b) Copy a Customer variable into another variable. If you change the customer's
   name through one variable, what does the other variable show?
   The other variable shows the new name as well. Customer is a class (a
   reference type), so assigning one variable to another only copies the
   reference to the same object in memory, not the object itself. Both variables
   point to the same Customer instance.


02. Encapsulation

a) Identify at least three problems with this design from an encapsulation perspective.
   1. No validation: all the fields are public, so any code can assign invalid
      values like a negative Weight, a zero or negative DeliveryFee, or an empty
      Description.
   2. No control over access: outside code can directly read and overwrite every
      field at any time. We cannot make a field read-only or force updates to go
      through a method.
   3. Hard to change later: because other code depends directly on the internal
      fields, changing a field's name, type, or adding logic when getting/setting
      its value later can break existing code.

b) How could private fields and public properties improve this design?
   Making the fields private hides the internal data so outside code cannot
   touch it directly. Public properties give us a controlled way to expose that
   data: we can add validation inside the setter (for example, rejecting empty
   strings or values <= 0 and keeping the old value), restrict writing using a
   private setter or getter-only property, and add calculated properties like
   EstimatedCost without storing an extra field. We can also change how the data
   is stored internally later without breaking code that uses the struct.
*/

using System;

namespace SmartDeliverySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();
            DeliveryAddress firstAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter shipment {i} data");

                Console.Write("Tracking code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                double weight;
                while (!double.TryParse(Console.ReadLine(), out weight))
                {
                    Console.Write("Please enter a valid number for weight: ");
                }

                Console.Write("Delivery fee: ");
                decimal deliveryFee;
                while (!decimal.TryParse(Console.ReadLine(), out deliveryFee))
                {
                    Console.Write("Please enter a valid number for delivery fee: ");
                }

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building number: ");
                int buildingNumber;
                while (!int.TryParse(Console.ReadLine(), out buildingNumber))
                {
                    Console.Write("Please enter a valid integer for building number: ");
                }

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
                if (i == 1)
                {
                    firstAddress = destination;
                }

                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

                Console.WriteLine();
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                    shipment.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Delivery center is full. Could not add shipment.");
                }

                Console.WriteLine();
            }

            DeliveryAddress copiedAddress = firstAddress;
            copiedAddress.BuildingNumber = 20;
            copiedAddress.Street = "Makram Ebeid Street";

            Console.WriteLine("--- Struct copy test ---");
            Console.WriteLine($"Original address: {firstAddress.GetFullAddress()}");
            Console.WriteLine($"Copied address: {copiedAddress.GetFullAddress()}");
        }
    }
}
