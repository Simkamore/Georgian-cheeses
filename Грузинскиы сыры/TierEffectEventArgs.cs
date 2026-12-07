using System;
using Грузинский_сыры.Models;

namespace Грузинский_сыры.Helpers
{
    public class TierEffectEventArgs : EventArgs
    {
        public TierEffect Effect { get; }
        public DishImage Image { get; }

        public TierEffectEventArgs(TierEffect effect, DishImage image)
        {
            Effect = effect;
            Image = image;
        }
    }
}