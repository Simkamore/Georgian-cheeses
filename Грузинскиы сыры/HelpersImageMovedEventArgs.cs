using System;
using Грузинский_сыры.Models;

namespace Грузинский_сыры.Helpers
{
    public class ImageMovedEventArgs : EventArgs
    {
        public DishImage Image { get; }
        public string Destination { get; } 

        public ImageMovedEventArgs(DishImage image, string destination)
        {
            Image = image;
            Destination = destination;
        }
    }
}