using System;

/// <summary>
/// This class manages the delegate and timer for the simulation clock. It raises an event every tick, where the object uses this
/// event to update the positions of the planets and other objects in the simulation.



namespace SpaceSim
{
    public delegate void TickHandler(double days);

    public class SimulationClock
    {
        public event TickHandler? DoTick;
        private System.Timers.Timer _timer; 
        private double _totalDays = 0;
        public double Speed { get; set; } = 0.1;

        public SimulationClock()
        {
            _timer = new System.Timers.Timer(16);
            _timer.AutoReset = true;
            _timer.Elapsed += (s, e) =>
            {
                _totalDays += (Speed * 0.1);
                DoTick?.Invoke(_totalDays);
            };
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
    }
}