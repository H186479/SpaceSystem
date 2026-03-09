using System;
using System.Collections.Generic;
using SpaceSim;

public class Astronomy
{
    public static void Main()
    {
        doConsoleProgramme();
    }

    public static void doConsoleProgramme()
    {
        Console.WriteLine("Welcome to the Solar System Simulator!");
        Console.WriteLine("Write a number of days since time 0 to get its exact position on this day: ");
        if (!int.TryParse(Console.ReadLine(), out int days))
        {
            Console.WriteLine("Invalid input, days set to 0.");
            days = 0;
        }

        Console.WriteLine("Write the name of a planet to get information about it, and its moons: ");
        string planetname = Console.ReadLine();

        List<SpaceObject> solarSystem = InitSolarSystem();
        List<SpaceObject> sortedByUserInput = new List<SpaceObject>();

        foreach (SpaceObject obj in solarSystem)
        {
            if (planetname.ToLower() == obj.Name.ToLower())
            {
                sortedByUserInput.Add(obj);
            }
        }

        if (sortedByUserInput.Count == 0)
        {
            Console.WriteLine("Planet not found. Adding the Sun and its orbitals...");
            foreach (SpaceObject obj in solarSystem)
            {
                if (obj.Name.ToLower() == "sun")
                {
                    sortedByUserInput.Add(obj);
                    planetname = "sun";
                    break;
                }
            }
        }

        foreach (SpaceObject moon in solarSystem)
        {
            if (moon is OrbitalObject orbital)
            {
                var parent = orbital.Parent;
                if (parent != null && parent.Name.ToLower() == planetname.ToLower())
                {
                    sortedByUserInput.Add(moon);
                }
            }
        }

        foreach (SpaceObject obj in sortedByUserInput)
        {
            if (obj != null)
            {
                var pos = obj.GetPosition(days);
                Console.WriteLine($"Name: {obj.Name,-10}  Position x: {pos.x:F2}  Position y: {pos.y:F2}");
            }
        }
    }

    public static List<SpaceObject> InitSolarSystem()
    {
        Star sun = new Star("Sun");

        // Planets
        Planet mercury = new Planet("Mercury", 57910, 87.97, sun) { ObjectRadius = 2440, RotationalPeriod = 58.65, ObjectColor = "Gray" };
        Planet venus = new Planet("Venus", 108200, 224.7, sun) { ObjectRadius = 6052, RotationalPeriod = 243, ObjectColor = "Yellow" };
        Planet earth = new Planet("Earth", 149600, 365.26, sun) { ObjectRadius = 6371, RotationalPeriod = 0.99, ObjectColor = "Blue" };
        Planet mars = new Planet("Mars", 227940, 686.98, sun) { ObjectRadius = 3390, RotationalPeriod = 1.03, ObjectColor = "Red" };
        Planet jupiter = new Planet("Jupiter", 778330, 4332.71, sun) { ObjectRadius = 69911, RotationalPeriod = 0.41, ObjectColor = "Orange" };
        Planet saturn = new Planet("Saturn", 1429400, 10759.5, sun) { ObjectRadius = 58232, RotationalPeriod = 0.45, ObjectColor = "Gold" };
        Planet uranus = new Planet("Uranus", 2870990, 30685, sun) { ObjectRadius = 25362, RotationalPeriod = 0.72, ObjectColor = "Cyan" };
        Planet neptune = new Planet("Neptune", 4504300, 60190, sun) { ObjectRadius = 24622, RotationalPeriod = 0.67, ObjectColor = "Blue" };
        DwarfPlanet pluto = new DwarfPlanet("Pluto", 5913520, 90550, sun) { ObjectRadius = 1188, RotationalPeriod = 6.39, ObjectColor = "Brown" };

        // Moons

        // Earth
        Moon moon = new Moon("Moon", 38440, 100.0, earth) { ObjectRadius = 1737, RotationalPeriod = 546.4, ObjectColor = "Gray" };

        // Mars
        Moon phobos = new Moon("Phobos", 9370, 40.0, mars) { ObjectRadius = 11, RotationalPeriod = 6.4, ObjectColor = "Gray" };
        Moon deimos = new Moon("Deimos", 23460, 60.0, mars) { ObjectRadius = 6, RotationalPeriod = 25.2, ObjectColor = "Gray" };

        // Jupiter
        Moon metis = new Moon("Metis", 128000, 30.0, jupiter) { ObjectRadius = 21, RotationalPeriod = 5.8, ObjectColor = "Gray" };
        Moon andrastea = new Moon("Andrastea", 129000, 35.0, jupiter) { ObjectRadius = 10, RotationalPeriod = 6.0, ObjectColor = "Gray" };
        Moon amalthea = new Moon("Amalthea", 181400, 45.0, jupiter) { ObjectRadius = 83, RotationalPeriod = 10.0, ObjectColor = "Red" };
        Moon thebe = new Moon("Thebe", 222500, 55.0, jupiter) { ObjectRadius = 49, RotationalPeriod = 13.4, ObjectColor = "Brown" };
        Moon io = new Moon("Io", 421700, 70.0, jupiter) { ObjectRadius = 1821, RotationalPeriod = 35.4, ObjectColor = "Yellow" };
        Moon europa = new Moon("Europa", 671100, 90.0, jupiter) { ObjectRadius = 1560, RotationalPeriod = 71.0, ObjectColor = "White" };
        Moon ganymede = new Moon("Ganymede", 1070400, 120.0, jupiter) { ObjectRadius = 2634, RotationalPeriod = 143.0, ObjectColor = "Gray" };
        Moon callisto = new Moon("Callisto", 1882700, 160.0, jupiter) { ObjectRadius = 2410, RotationalPeriod = 333.8, ObjectColor = "Gray" };

        // Saturn
        Moon pan = new Moon("Pan", 133500, 35.0, saturn) { ObjectRadius = 14, RotationalPeriod = 11.4, ObjectColor = "Gray" };
        Moon atlas = new Moon("Atlas", 137600, 40.0, saturn) { ObjectRadius = 15, RotationalPeriod = 12.0, ObjectColor = "Gray" };
        Moon prometheus = new Moon("Prometheus", 139300, 45.0, saturn) { ObjectRadius = 86, RotationalPeriod = 12.2, ObjectColor = "Gray" };
        Moon titan = new Moon("Titan", 1221800, 150.0, saturn) { ObjectRadius = 2575, RotationalPeriod = 319.0, ObjectColor = "Orange" };
        Moon iapetus = new Moon("Iapetus", 3560800, 300.0, saturn) { ObjectRadius = 734, RotationalPeriod = 1586.4, ObjectColor = "Gray" };

        // Uranus
        Moon cordelia = new Moon("Cordelia", 49700, 40.0, uranus) { ObjectRadius = 20, RotationalPeriod = 6.8, ObjectColor = "Gray" };
        Moon ophelia = new Moon("Ophelia", 53700, 45.0, uranus) { ObjectRadius = 20, RotationalPeriod = 7.6, ObjectColor = "Gray" };
        Moon miranda = new Moon("Miranda", 129300, 60.0, uranus) { ObjectRadius = 235, RotationalPeriod = 28.2, ObjectColor = "Gray" };
        Moon ariel = new Moon("Ariel", 191000, 80.0, uranus) { ObjectRadius = 578, RotationalPeriod = 50.4, ObjectColor = "Gray" };
        Moon umbriel = new Moon("Umbriel", 266000, 110.0, uranus) { ObjectRadius = 584, RotationalPeriod = 82.8, ObjectColor = "Gray" };
        Moon titania = new Moon("Titania", 435900, 150.0, uranus) { ObjectRadius = 788, RotationalPeriod = 174.2, ObjectColor = "Gray" };
        Moon oberon = new Moon("Oberon", 583500, 200.0, uranus) { ObjectRadius = 761, RotationalPeriod = 269.2, ObjectColor = "Gray" };

        // Neptune
        Moon naiad = new Moon("Naiad", 48200, 40.0, neptune) { ObjectRadius = 10, RotationalPeriod = 5.8, ObjectColor = "Gray" };
        Moon thalassa = new Moon("Thalassa", 50000, 45.0, neptune) { ObjectRadius = 10, RotationalPeriod = 62, ObjectColor = "Gray" };
        Moon triton = new Moon("Triton", 354700, 100.0, neptune) { ObjectRadius = 1353, RotationalPeriod = 117.6, ObjectColor = "Gray" };

        // Pluto
        Moon charon = new Moon("Charon", 19600, 80.0, pluto) { ObjectRadius = 606, RotationalPeriod = 127.8, ObjectColor = "Gray" };

        List<SpaceObject> objects = new List<SpaceObject>
        {
            sun, mercury, venus, earth, mars, jupiter, saturn, uranus, neptune, pluto,
            moon, phobos, deimos, metis, andrastea, amalthea, thebe, io, europa,
            ganymede, callisto, pan, atlas, prometheus, titan, iapetus,
            cordelia, ophelia, miranda, ariel, umbriel, titania, oberon,
            naiad, thalassa, triton, charon
        };

        return objects;
    }
}