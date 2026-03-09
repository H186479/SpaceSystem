using System;
using System.Collections.Generic;
using SpaceSim;

namespace SpaceSim
{
    public class Astronomy
    {
        public static void Main()
        {
            doConsoleProgramme();

        }

        /// <summary>
        /// Runs an interactive console application that simulates the solar system, allowing users to input a number of
        /// days and a planet name to retrieve the planet's position and information about its moons.
        /// </summary>
        /// <remarks>If the user enters an invalid number of days, the simulation defaults to day 0. If the
        /// specified planet is not found, the application displays information for the Sun and its orbitals instead. The
        /// method initializes the solar system, processes user input, and outputs the position and related data for the
        /// selected celestial body and its moons.</remarks>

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


        /// <summary>
        /// Initializes and returns a collection of space objects representing the major celestial bodies in the solar
        /// system, including the sun, planets, dwarf planets, and their moons.
        /// </summary>
        /// <remarks>The returned list provides a structured representation of the solar system suitable for
        /// simulation, visualization, or educational purposes. Each object in the list contains relevant attributes such as
        /// name, distance from the sun or parent body, orbital and rotational periods, and color. The method is static and
        /// does not require an instance of the containing class.</remarks>
        /// <returns>A list of <see cref="SpaceObject"/> instances that includes the sun, all major planets, the dwarf planet Pluto,
        /// and a representative set of their natural satellites.</returns>
        public static List<SpaceObject> InitSolarSystem()
        {

            //Star (Centre)
            Star sun = new Star("Sun");

            //Planets
            Planet mercury = new Planet("Mercury", 57910, 87.97, sun) { ObjectRadius = 2440, RotationalPeriod = 58.65, ObjectColor = "Gray" };
            Planet venus = new Planet("Venus", 108200, 224.7, sun) { ObjectRadius = 6052, RotationalPeriod = 243, ObjectColor = "Yellow" };
            Planet earth = new Planet("Earth", 149600, 365.26, sun) { ObjectRadius = 6371, RotationalPeriod = 0.99, ObjectColor = "Blue" };
            Planet mars = new Planet("Mars", 227940, 686.98, sun) { ObjectRadius = 3390, RotationalPeriod = 1.03, ObjectColor = "Red" };
            Planet jupiter = new Planet("Jupiter", 778330, 4332.71, sun) { ObjectRadius = 69911, RotationalPeriod = 0.41, ObjectColor = "Orange" };
            Planet saturn = new Planet("Saturn", 1429400, 10759.5, sun) { ObjectRadius = 58232, RotationalPeriod = 0.45, ObjectColor = "Gold" };
            Planet uranus = new Planet("Uranus", 2870990, 30685, sun) { ObjectRadius = 25362, RotationalPeriod = 0.72, ObjectColor = "Cyan" };
            Planet neptune = new Planet("Neptune", 4504300, 60190, sun) { ObjectRadius = 24622, RotationalPeriod = 0.67, ObjectColor = "Blue" };

            //Dvergplanets
            DwarfPlanet pluto = new DwarfPlanet("Pluto", 5913520, 90550, sun) { ObjectRadius = 1188, RotationalPeriod = 6.39, ObjectColor = "Brown" };

            //Moons
            //Belongs to Earth
            Moon moon = new Moon("Moon", 384, 27.32, earth) { ObjectRadius = 1737, RotationalPeriod = 27.32, ObjectColor = "Gray" };

            //Belongs to Mars
            Moon phobos = new Moon("Phobos", 9, 0.32, mars) { ObjectRadius = 11, RotationalPeriod = 0.32, ObjectColor = "Gray" };
            Moon deimos = new Moon("Deimos", 23, 1.26, mars) { ObjectRadius = 6, RotationalPeriod = 1.26, ObjectColor = "Gray" };

            //Belongs to Jupiter
            Moon metis = new Moon("Metis", 128, 0.29, jupiter) { ObjectRadius = 21, RotationalPeriod = 0.29, ObjectColor = "Gray" };
            Moon andrastea = new Moon("Andrastea", 149, 0.30, jupiter) { ObjectRadius = 10, RotationalPeriod = 0.30, ObjectColor = "Gray" };
            Moon amalthea = new Moon("Amalthea", 181, 0.50, jupiter) { ObjectRadius = 83, RotationalPeriod = 0.50, ObjectColor = "Red" };
            Moon thebe = new Moon("Thebe", 222, 0.67, jupiter) { ObjectRadius = 49, RotationalPeriod = 0.67, ObjectColor = "Brown" };
            Moon io = new Moon("Io", 422, 1.77, jupiter) { ObjectRadius = 1821, RotationalPeriod = 1.77, ObjectColor = "Yellow" };
            Moon europa = new Moon("Europa", 671, 3.55, jupiter) { ObjectRadius = 1560, RotationalPeriod = 3.55, ObjectColor = "White" };
            Moon ganymede = new Moon("Ganymede", 1070, 7.15, jupiter) { ObjectRadius = 2634, RotationalPeriod = 7.15, ObjectColor = "Gray" };
            Moon callisto = new Moon("Callisto", 1883, 16.69, jupiter) { ObjectRadius = 2410, RotationalPeriod = 16.69, ObjectColor = "Gray" };
            Moon leda = new Moon("Leda", 11094, 238.72, jupiter) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon himalia = new Moon("Himalia", 11480, 250.57, jupiter) { ObjectRadius = 85, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon lysithea = new Moon("Lysithea", 11720, 259.20, jupiter) { ObjectRadius = 18, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon elara = new Moon("Elara", 11750, 259.64, jupiter) { ObjectRadius = 43, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon ananke = new Moon("Ananke", 21250, 631.93, jupiter) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon carme = new Moon("Carme", 23140, 692.71, jupiter) { ObjectRadius = 23, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon pasiphae = new Moon("Pasiphae", 23560, 735.33, jupiter) { ObjectRadius = 30, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon sinope = new Moon("Sinope", 23600, 758.85, jupiter) { ObjectRadius = 20, RotationalPeriod = 0.25, ObjectColor = "Gray" };


            //Belongs to Saturn
            Moon pan = new Moon("Pan", 133, 0.57, saturn) { ObjectRadius = 14, RotationalPeriod = 0.57, ObjectColor = "Gray" };
            Moon atlas = new Moon("Atlas", 137, 0.60, saturn) { ObjectRadius = 15, RotationalPeriod = 0.60, ObjectColor = "Gray" };
            Moon prometheus = new Moon("Prometheus", 139, 0.61, saturn) { ObjectRadius = 86, RotationalPeriod = 0.61, ObjectColor = "Gray" };
            Moon pandora = new Moon("Pandora", 141, 0.63, saturn) { ObjectRadius = 81, RotationalPeriod = 0.63, ObjectColor = "Gray" };
            Moon epimetheus = new Moon("Epimetheus", 151, 0.69, saturn) { ObjectRadius = 58, RotationalPeriod = 0.69, ObjectColor = "Gray" };
            Moon janus = new Moon("Janus", 151, 0.69, saturn) { ObjectRadius = 89, RotationalPeriod = 0.69, ObjectColor = "Gray" };
            Moon mimas = new Moon("Mimas", 185, 0.94, saturn) { ObjectRadius = 198, RotationalPeriod = 0.94, ObjectColor = "Gray" };
            Moon enceladus = new Moon("Enceladus", 238, 1.37, saturn) { ObjectRadius = 252, RotationalPeriod = 1.37, ObjectColor = "White" };
            Moon tethys = new Moon("Tethys", 295, 1.89, saturn) { ObjectRadius = 531, RotationalPeriod = 1.89, ObjectColor = "Gray" };
            Moon telesto = new Moon("Telesto", 295, 1.89, saturn) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon calypso = new Moon("Calypso", 295, 1.89, saturn) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon dione = new Moon("Dione", 377, 2.74, saturn) { ObjectRadius = 561, RotationalPeriod = 2.74, ObjectColor = "Gray" };
            Moon helene = new Moon("Helene", 377, 2.74, saturn) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon rhea = new Moon("Rhea", 527, 4.52, saturn) { ObjectRadius = 764, RotationalPeriod = 4.52, ObjectColor = "Gray" };
            Moon titan = new Moon("Titan", 1222, 15.95, saturn) { ObjectRadius = 2575, RotationalPeriod = 15.95, ObjectColor = "Orange" };
            Moon hyperion = new Moon("Hyperion", 1481, 21.28, saturn) { ObjectRadius = 135, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon iapetus = new Moon("Iapetus", 3561, 79.32, saturn) { ObjectRadius = 734, RotationalPeriod = 79.32, ObjectColor = "Gray" };
            Moon phoebe = new Moon("Phoebe", 12939, 550.48, saturn) { ObjectRadius = 106, RotationalPeriod = 0.25, ObjectColor = "Gray" };

            //Belongs to Uranus
            Moon cordelia = new Moon("Cordelia", 49, 0.34, uranus) { ObjectRadius = 20, RotationalPeriod = 0.34, ObjectColor = "Gray" };
            Moon ophelia = new Moon("Ophelia", 53, 0.38, uranus) { ObjectRadius = 20, RotationalPeriod = 0.38, ObjectColor = "Gray" };
            Moon bianca = new Moon("Bianca", 59, 0.43, uranus) { ObjectRadius = 10, RotationalPeriod = 0.43, ObjectColor = "Gray" };
            Moon cressida = new Moon("Cressida", 62, 0.46, uranus) { ObjectRadius = 20, RotationalPeriod = 0.46, ObjectColor = "Gray" };
            Moon desdemona = new Moon("Desdemona", 63, 0.47, uranus) { ObjectRadius = 10, RotationalPeriod = 0.47, ObjectColor = "Gray" };
            Moon juliet = new Moon("Juliet", 64, 0.49, uranus) { ObjectRadius = 20, RotationalPeriod = 0.49, ObjectColor = "Gray" };
            Moon portia = new Moon("Portia", 66, 0.51, uranus) { ObjectRadius = 20, RotationalPeriod = 0.51, ObjectColor = "Gray" };
            Moon rosalind = new Moon("Rosalind", 69, 0.56, uranus) { ObjectRadius = 10, RotationalPeriod = 0.56, ObjectColor = "Gray" };
            Moon belinda = new Moon("Belinda", 75, 0.62, uranus) { ObjectRadius = 10, RotationalPeriod = 0.62, ObjectColor = "Gray" };
            Moon puck = new Moon("Puck", 86, 0.76, uranus) { ObjectRadius = 81, RotationalPeriod = 0.76, ObjectColor = "Gray" };
            Moon miranda = new Moon("Miranda", 129, 1.41, uranus) { ObjectRadius = 235, RotationalPeriod = 1.41, ObjectColor = "Gray" };
            Moon ariel = new Moon("Ariel", 191, 2.52, uranus) { ObjectRadius = 578, RotationalPeriod = 2.52, ObjectColor = "Gray" };
            Moon umbriel = new Moon("Umbriel", 266, 4.14, uranus) { ObjectRadius = 584, RotationalPeriod = 4.14, ObjectColor = "Gray" };
            Moon titania = new Moon("Titania", 436, 8.71, uranus) { ObjectRadius = 788, RotationalPeriod = 8.71, ObjectColor = "Gray" };
            Moon oberon = new Moon("Oberon", 583, 13.46, uranus) { ObjectRadius = 761, RotationalPeriod = 13.46, ObjectColor = "Gray" };
            Moon caliban = new Moon("Caliban", 7238, 579.26, uranus) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon stephano = new Moon("Stephano", 8000, 677.23, uranus) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon sycorax = new Moon("Sycorax", 12000, 1283.20, uranus) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon prospero = new Moon("Prospero", 16000, 1970.21, uranus) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon setebos = new Moon("Setebos", 17681, 2224.16, uranus) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };


            //Belongs to Neptune
            Moon naiad = new Moon("Naiad", 48, 0.29, neptune) { ObjectRadius = 10, RotationalPeriod = 0.29, ObjectColor = "Gray" };
            Moon thalassa = new Moon("Thalassa", 50, 0.31, neptune) { ObjectRadius = 10, RotationalPeriod = 0.31, ObjectColor = "Gray" };
            Moon despina = new Moon("Despina", 53, 0.34, neptune) { ObjectRadius = 10, RotationalPeriod = 0.34, ObjectColor = "Gray" };
            Moon galatea = new Moon("Galatea", 62, 0.43, neptune) { ObjectRadius = 10, RotationalPeriod = 0.43, ObjectColor = "Gray" };
            Moon larissa = new Moon("Larissa", 73, 0.55, neptune) { ObjectRadius = 10, RotationalPeriod = 0.55, ObjectColor = "Gray" };
            Moon proteus = new Moon("Proteus", 117, 1.12, neptune) { ObjectRadius = 210, RotationalPeriod = 1.12, ObjectColor = "Gray" };
            Moon triton = new Moon("Triton", 355, 5.88, neptune) { ObjectRadius = 1353, RotationalPeriod = 5.88, ObjectColor = "Gray" };
            Moon nereid = new Moon("Nereid", 5513, 360.14, neptune) { ObjectRadius = 170, RotationalPeriod = 360.14, ObjectColor = "Gray" };

            //Belongs to Pluto
            Moon charon = new Moon("Charon", 20, 6.39, pluto) { ObjectRadius = 606, RotationalPeriod = 6.39, ObjectColor = "Gray" };
            Moon nix = new Moon("Nix", 49, 24.86, pluto) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };
            Moon hydra = new Moon("Hydra", 64, 38.20, pluto) { ObjectRadius = 10, RotationalPeriod = 0.25, ObjectColor = "Gray" };

            List<SpaceObject> objects = new List<SpaceObject>
        {
            sun, mercury, venus, earth, mars, jupiter, saturn, uranus, neptune, pluto, moon, phobos, deimos, metis, andrastea, amalthea, thebe, io, europa, ganymede, callisto, leda, himalia, lysithea, elara, ananke, carme, pasiphae, sinope,
            pan, atlas, prometheus, pandora, epimetheus, janus, mimas, enceladus, tethys, telesto, calypso, dione, helene, rhea, titan, hyperion, iapetus, phoebe,
            cordelia, ophelia, bianca, cressida, desdemona, juliet, portia, rosalind, belinda, puck, miranda, ariel, umbriel, titania, oberon, caliban, stephano, sycorax, prospero, setebos,
            naiad, thalassa, despina, galatea, larissa, proteus, triton, nereid,
            charon, nix, hydra
        };

            return objects;
        }
    }
}