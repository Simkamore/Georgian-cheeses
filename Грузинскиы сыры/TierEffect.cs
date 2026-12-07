namespace Грузинский_сыры.Models
{
    public abstract class TierEffect
    {
        public abstract string DisplayName { get; }
    }

    public class SoundEffect : TierEffect
    {
        public string SoundPath { get; set; } = "";
        public override string DisplayName => "Звук";
    }

    public class FlashEffect : TierEffect
    {
        public string ImagePath { get; set; } = "";
        public override string DisplayName => "Вспышка";
    }
}