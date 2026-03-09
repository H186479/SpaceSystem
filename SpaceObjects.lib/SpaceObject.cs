using System;
using System.Runtime.CompilerServices;
///<summary>
///Class for SpaceObject, including those who stay in the same position and those who orbit around other objects
///</summary>

namespace SpaceSim {
    public class SpaceObject { 
        public string Name { get; protected set;}

        public double CurrentX { get; protected set; }
        public double CurrentY { get; protected set; }
        public SpaceObject(String name) {
            this.Name = name;
        }

        public void OnTick(double days)
        {
            var pos = GetPosition(days);
            CurrentX = pos.x;
            CurrentY = pos.y;
        }
        public virtual void Draw() {
            Console.WriteLine(Name);
        }
        public virtual (double x, double y) GetPosition(double time) {
            return (0, 0);
        }

    }

    /// <summary>
    /// A Star stays in one position the whole time, while other objects orbit around it.
    /// </summary>
    public class Star : SpaceObject
    {
        public Star(String name) : base(name) { }
        public override void Draw()
        {
            Console.Write("Star  : ");
            base.Draw();
        }

        public override (double x, double y) GetPosition(double time)
        {
            return (0, 0);
        }
    }

    /// <summary>
    /// Object that orbit around other objects, such as planets, moons, and asteroids.
    /// </summary>
    public abstract class OrbitalObject : SpaceObject
    {
        public SpaceObject Parent { get; set; }
        public double OrbitalRadius { get; set; }
        public double OrbitalPeriod { get; set; }
        public double ObjectRadius { get; set; }
        public double RotationalPeriod { get; set; }
        public string ObjectColor { get; set; } = "White";

        public OrbitalObject(string name, double orbitalRadius, double orbitalPeriod, SpaceObject parent)
        : base(name)
        {
            OrbitalRadius = orbitalRadius;
            OrbitalPeriod = orbitalPeriod;
            Parent = parent;
        }


        public override (double x, double y) GetPosition(double time)
        {
            double angle = (time / OrbitalPeriod) * (2 * Math.PI);

            double relX = OrbitalRadius * Math.Cos(angle);
            double relY = OrbitalRadius * Math.Sin(angle);

            var (parentX, parentY) = Parent.GetPosition(time);

            return (parentX + relX, parentY + relY);
        }

        public override void Draw()
        {
            Console.Write("Orbital Object: ");
            base.Draw();
        }
    }

    /// <summary>
    /// Class for Planet, with the needed properties to calculate position and so on.
    /// </summary>
    public class Planet : OrbitalObject
    {
        public Planet(String name, double orbitalRadius, double orbitalPeriod, SpaceObject parent) : base(name, orbitalRadius, orbitalPeriod, parent) { }
        public override void Draw()
        {
            Console.Write("Planet: ");
            base.Draw();
        }
    }

    /// <summary>
    /// Class for Dwarf Planet, has the exact same properties as Planet, but is classified differently in astronomy.
    /// </summary>
    public class DwarfPlanet : OrbitalObject
    {
        public DwarfPlanet(string name, double orbitalRadius, double orbitalPeriod, SpaceObject parent)
            : base(name, orbitalRadius, orbitalPeriod, parent) { }

        public override void Draw()
        {
            Console.Write("Dwarf Planet: ");
            base.Draw();
        }
    }

    /// <summary>
    /// Object for Moon, can add a parent object to orbit around, may also exist without a parent.
    /// </summary>
    public class Moon : OrbitalObject
    {
        public Moon(String name, double orbitalRadius, double orbitalPeriod, OrbitalObject parent) : base(name, orbitalRadius, orbitalPeriod, parent)
        {
            Parent = parent;
        }

        public override void Draw()
        {
            Console.Write("Moon  : ");
            base.Draw();
        }

    }

    /// <summary>
    /// Class for Asteroid, same properties as Planet, but is classified differently in astronomy.
    /// </summary>
    public class Asteroid : OrbitalObject
    {
        public Asteroid(String name, double orbitalRadius, double orbitalPeriod, SpaceObject parent) : base(name, orbitalRadius, orbitalPeriod, parent) { }
        public override void Draw()
        {
            Console.Write("Asteroid: ");
            base.Draw();
        }
    }
}
