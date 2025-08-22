using System;
using System.Collections.Generic;

class Parcel
{
    public double Length { get; private set; }
    public double Width { get; private set; }
    public double Height { get; private set; }
    public double Weight { get; private set; }
    public string Zone { get; private set; }
    public string Speed { get; private set; }

    private const double DimensionalFactor = 166; // Dimensional weight factor (cubic inches per pound)
    private const double MaxDimension = 108; // Maximum dimension in inches
    private const double MaxGirth = 130; // Maximum girth (2*(width+height)) in inches
    private const double MaxWeight = 70; // Maximum weight in pounds

    public Parcel(double length, double width, double height, double weight, string zone, string speed)
    {
        ValidateDimensions(length, width, height, weight);

        Length = length;
        Width = width;
        Height = height;
        Weight = weight;
        Zone = zone.ToUpper();
        Speed = speed.ToUpper();
    }

    private void ValidateDimensions(double length, double width, double height, double weight)
    {
        if (length <= 0 || width <= 0 || height <= 0 || weight <= 0)
            throw new ArgumentException("All dimensions and weight must be positive numbers.");

        if (length > MaxDimension || width > MaxDimension || height > MaxDimension)
            throw new ArgumentException($"No dimension can exceed {MaxDimension} inches.");

        double girth = 2 * (width + height);
        if (girth > MaxGirth)
            throw new ArgumentException($"Girth (2*(width+height)) cannot exceed {MaxGirth} inches.");

        if (weight > MaxWeight)
            throw new ArgumentException($"Weight cannot exceed {MaxWeight} pounds.");
    }

    public double CalculateDimensionalWeight()
    {
        return (Length * Width * Height) / DimensionalFactor;
    }

    public double GetBillableWeight()
    {
        double dimensionalWeight = CalculateDimensionalWeight();
        return Math.Max(Weight, dimensionalWeight);
    }

    public double GetZoneMultiplier()
    {
        return Zone switch
        {
            "LOCAL" => 1.0,
            "REGIONAL" => 1.5,
            "NATIONAL" => 2.0,
            "INTERNATIONAL" => 3.0,
            _ => throw new ArgumentException($"Unknown zone: {Zone}")
        };
    }

    public double GetSpeedMultiplier()
    {
        return Speed switch
        {
            "STANDARD" => 1.0,
            "EXPRESS" => 2.0,
            _ => throw new ArgumentException($"Unknown speed: {Speed}")
        };
    }

    public double CalculateShippingCost()
    {
        double billableWeight = GetBillableWeight();
        double zoneMultiplier = GetZoneMultiplier();
        double speedMultiplier = GetSpeedMultiplier();
        double baseRate = 5.0; // Base rate per pound

        return billableWeight * baseRate * zoneMultiplier * speedMultiplier;
    }

    public void DisplayShippingEstimate()
    {
        try
        {
            double dimensionalWeight = CalculateDimensionalWeight();
            double billableWeight = GetBillableWeight();
            double cost = CalculateShippingCost();

            Console.WriteLine($"\n=== SHIPPING ESTIMATE ===");
            Console.WriteLine($"Dimensions: {Length}″ × {Width}″ × {Height}″");
            Console.WriteLine($"Actual Weight: {Weight} lbs");
            Console.WriteLine($"Dimensional Weight: {dimensionalWeight:F2} lbs");
            Console.WriteLine($"Billable Weight: {billableWeight:F2} lbs");
            Console.WriteLine($"Zone: {Zone}, Speed: {Speed}");
            Console.WriteLine($"Total Cost: ${cost:F2}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

class ShippingEstimator
{
    public static Parcel CreateParcel()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nEnter parcel details:");

                double length = GetPositiveDouble("Length (inches): ");
                double width = GetPositiveDouble("Width (inches): ");
                double height = GetPositiveDouble("Height (inches): ");
                double weight = GetPositiveDouble("Weight (pounds): ");

                Console.Write("Zone (local/regional/national/international): ");
                string zone = Console.ReadLine();

                Console.Write("Speed (standard/express): ");
                string speed = Console.ReadLine();

                return new Parcel(length, width, height, weight, zone, speed);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Invalid input: {ex.Message}");
                Console.WriteLine("Please try again.");
            }
        }
    }

    private static double GetPositiveDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
            {
                return value;
            }
            Console.WriteLine("Invalid input. Please enter a positive number.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== PARCEL SHIPPING ESTIMATOR ===");

        // Example parcels
        Console.WriteLine("\nExample 1: Small local package");
        try
        {
            var parcel1 = new Parcel(12, 8, 6, 2, "local", "standard");
            parcel1.DisplayShippingEstimate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nExample 2: Large express national shipment");
        try
        {
            var parcel2 = new Parcel(24, 18, 12, 15, "national", "express");
            parcel2.DisplayShippingEstimate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nExample 3: Light but bulky international package");
        try
        {
            var parcel3 = new Parcel(36, 24, 18, 5, "international", "standard");
            parcel3.DisplayShippingEstimate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Interactive mode
        Console.WriteLine("\n CREATE YOUR OWN PARCEL ");
        while (true)
        {
            try
            {
                var parcel = ShippingEstimator.CreateParcel();
                parcel.DisplayShippingEstimate();

                Console.Write("\nCreate another parcel? (yes/no): ");
                string response = Console.ReadLine().Trim().ToLower();
                if (response != "yes")
                    break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
