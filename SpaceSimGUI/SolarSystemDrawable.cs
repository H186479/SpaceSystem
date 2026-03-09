using System;
using System.Collections.Generic;
using System.Linq;
using SpaceSim;
using Microsoft.Maui.Graphics;

/// <summary>
/// Class for drawing the solar system on the canvas, including planets, moons, and their orbits. 
/// It handles the visual representation of the solar system based on the current focus object and zoom level.
/// 

namespace SpaceSimGUI
{
    public class SolarSystemDrawable : IDrawable
    {

        public bool ShowLabels { get; set; } = true;
        public bool ShowOrbits { get; set; } = true;
        public SpaceObject? FocusObject { get; set; } = null;
        public double Zoom { get; set; } = 20000;
        public double CurrentDays { get; set; } = 0;
        public List<SpaceObject> SolarSystem { get; set; } = new List<SpaceObject>();


        /// <summary>
        /// Method to draw the solar system on the canvas. 
        /// It calculates the positions of planets and moons based on their current state and the zoom level, 
        /// and renders them accordingly. It also handles drawing orbits and labels if enabled.
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="dirtyRect"></param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (canvas == null || SolarSystem == null) return;

            float centerX = dirtyRect.Width / 2;
            float centerY = dirtyRect.Height / 2;
            float sunVisualRadius = 25;

            float cameraOffsetX = 0;
            float cameraOffsetY = 0;

            if (FocusObject != null && FocusObject is not Star)
            {
                double fRelX = FocusObject.CurrentX / Zoom;
                double fRelY = FocusObject.CurrentY / Zoom;
                double fAngle = Math.Atan2(fRelY, fRelX);
                float fRawDist = (float)Math.Sqrt(fRelX * fRelX + fRelY * fRelY);
                float fVisualDist = sunVisualRadius + 10 + fRawDist;

                cameraOffsetX = (float)(Math.Cos(fAngle) * fVisualDist);
                cameraOffsetY = (float)(Math.Sin(fAngle) * fVisualDist);
            }

            foreach (var obj in SolarSystem)
            {
                if (obj is Moon m && (FocusObject == null || m.Parent != FocusObject))
                    continue;

                double relX = obj.CurrentX / Zoom;
                double relY = obj.CurrentY / Zoom;
                float rawDist = (float)Math.Sqrt(relX * relX + relY * relY);

                float posX, posY;

                if (obj is Star)
                {
                    posX = centerX;
                    posY = centerY;
                }
                else if (obj is Moon moon && FocusObject == moon.Parent)
                {
                    double pRelX = moon.Parent.CurrentX / Zoom;
                    double pRelY = moon.Parent.CurrentY / Zoom;
                    double pAngle = Math.Atan2(pRelY, pRelX);
                    float pVisualDist = sunVisualRadius + 10 + (float)Math.Sqrt(pRelX * pRelX + pRelY * pRelY);

                    float pPosX = centerX + (float)(Math.Cos(pAngle) * pVisualDist);
                    float pPosY = centerY + (float)(Math.Sin(pAngle) * pVisualDist);

                    double diffX = moon.CurrentX - moon.Parent.CurrentX;
                    double diffY = moon.CurrentY - moon.Parent.CurrentY;
                    double moonAngle = Math.Atan2(diffY, diffX);
                    float moonVisualRadius = 40f + (float)(Math.Sqrt(moon.OrbitalRadius) * 0.5f);
                    posX = pPosX + (float)(Math.Cos(moonAngle) * moonVisualRadius);
                    posY = pPosY + (float)(Math.Sin(moonAngle) * moonVisualRadius);
                }
                else
                {
                    double angle = Math.Atan2(relY, relX);
                    float visualDist = sunVisualRadius + 10 + rawDist;
                    posX = centerX + (float)(Math.Cos(angle) * visualDist);
                    posY = centerY + (float)(Math.Sin(angle) * visualDist);

                    if (ShowOrbits && (FocusObject == null || FocusObject is Star) && (obj is Planet || obj is DwarfPlanet))
                    {
                        canvas.StrokeColor = Color.Parse("#333333");
                        canvas.DrawCircle(centerX, centerY, visualDist);
                    }
                }

                posX -= cameraOffsetX;
                posY -= cameraOffsetY;

                float displayRadius;
                if (obj is Star)
                {
                    canvas.FillColor = Colors.Yellow;
                    displayRadius = (FocusObject != null && FocusObject is not Star)
                        ? Math.Clamp((float)(700000 / Zoom), 5f, 100f)
                        : Math.Clamp(sunVisualRadius, 10f, 50f);
                }
                else
                {
                    var o = (OrbitalObject)obj;
                    canvas.FillColor = Color.Parse(o.ObjectColor ?? "White");
                    float baseSize = (float)(o.ObjectRadius / (Zoom / 10));
                    displayRadius = (o is Moon) ? Math.Clamp(baseSize, 0.5f, 2.5f) : Math.Clamp(baseSize, 4f, 15f);
                }

                canvas.FillEllipse(posX - displayRadius, posY - displayRadius, displayRadius * 2, displayRadius * 2);

                if (ShowLabels)
                {
                    canvas.FontColor = Colors.White;
                    canvas.DrawString(obj.Name, posX + displayRadius + 2, posY - displayRadius, HorizontalAlignment.Left);
                }
            }
        }
    }
}