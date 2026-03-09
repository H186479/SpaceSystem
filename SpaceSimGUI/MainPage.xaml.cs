using System;
using System.Collections.Generic;
using System.Linq;
using SpaceSim;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;


///<summary>
///Class for handeling the main page of the application,
///including initializing the solar system, managing user interactions,
///and updating the display based on user settings and selections.

namespace SpaceSimGUI
{
    public partial class MainPage : ContentPage
    {
        private SimulationClock _clock = null!;
        private SpaceObject? FocusObject;
        private SolarSystemDrawable SolarSystemDrawable = null!;
        private IEnumerable<SpaceObject> SolarSystem = Enumerable.Empty<SpaceObject>();

        public MainPage()
        {
            InitializeComponent();

            var allObjects = Astronomy.InitSolarSystem();
            SolarSystem = allObjects;

            SolarSystemDrawable = new SolarSystemDrawable();
            SolarSystemDrawable.SolarSystem = allObjects.ToList();
            SolarSystemView.Drawable = SolarSystemDrawable;

            List<string> planetNames = new List<string>();
            foreach (var obj in allObjects)
            {
                if (obj is Planet || obj is DwarfPlanet || obj is Star)
                {
                    planetNames.Add(obj.Name);
                }
            }
            PlanetPicker.ItemsSource = planetNames;

            _clock = new SimulationClock();
            _clock.Speed = 0.1;

            foreach (var obj in allObjects)
            {
                obj.OnTick(0);
                _clock.DoTick += obj.OnTick;
            }

            _clock.DoTick += (days) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    SolarSystemView?.Invalidate();
                });
            };

            _clock.Start();
        }


        /// <summary>
        /// Check if display settings have changed and update the drawable accordingly, 
        /// then invalidate the view to trigger a redraw with the new settings.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnDisplaySettingsChanged(object sender, ToggledEventArgs e)
        {
            if (SolarSystemDrawable != null)
            {
                SolarSystemDrawable.ShowLabels = LabelSwitch.IsToggled;
                SolarSystemDrawable.ShowOrbits = OrbitSwitch.IsToggled;
                SolarSystemView.Invalidate();
            }
        }

        /// <summary>
        /// MEthod used to handle the selection of a planet from the picker. 
        /// It updates the focus object and adjusts the zoom level based on the selected planet and its moons, 
        /// then invalidates the view to reflect the changes.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnPlanetSelected(object? sender, EventArgs e)
        {
            if (sender is not Picker picker) return;

            int selectedIndex = picker.SelectedIndex;

            if (selectedIndex != -1 && picker.ItemsSource != null)
            {
                var selectedName = picker.ItemsSource[selectedIndex]?.ToString();
                var hitObject = SolarSystem.FirstOrDefault(o => o.Name == selectedName);

                if (hitObject != null)
                {
                    FocusObject = hitObject;
                    SolarSystemDrawable.FocusObject = hitObject;

                    if (hitObject is Star)
                    {
                        SolarSystemDrawable.Zoom = 20000;
                    }
                    else
                    {
                        var moons = SolarSystem.OfType<OrbitalObject>()
                                               .Where(o => o.Parent == hitObject)
                                               .ToList();

                        if (moons.Any())
                        {
                            double maxRadius = moons.Max(m => m.OrbitalRadius);
                            SolarSystemDrawable.Zoom = Math.Max(maxRadius / 150, 0.1);
                        }
                        else
                        {
                            SolarSystemDrawable.Zoom = 500;
                        }
                    }
                    SolarSystemView?.Invalidate();
                }
            }
        }

        private void OnPointerPressed(object? sender, PointerEventArgs e)
        {
            ResetView();
        }

        /// <summary>
        /// Help-method used to reset the view to its default state when the user clicks on an empty area of the view.
        /// </summary>
        private void ResetView()
        {
            if (SolarSystemDrawable != null)
            {
                FocusObject = null;
                SolarSystemDrawable.FocusObject = null;
                SolarSystemDrawable.Zoom = 20000;
                PlanetPicker.SelectedIndex = -1;
                SolarSystemView.Invalidate();
            }
        }


        /// <summary>
        /// Method handeling the change of the simulation speed.
        /// It updates the speed of the simulation clock based on the new value from the event args,
        /// allowing the user to control how fast the simulation runs.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnSpeedChanged(object sender, ValueChangedEventArgs e)
        {
            if (_clock != null)
            {
                _clock.Speed = e.NewValue;
            }
        }

        private void OnGraphicsViewTapped(object sender, TappedEventArgs e)
        {
            return;
        }
    }
}