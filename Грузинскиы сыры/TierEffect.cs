using System.Collections.ObjectModel;

namespace Грузинский_сыры.Models
{
    public abstract class TierEffect
    {
        public abstract string DisplayName { get; }
    }

    public class SoundEffect : TierEffect
    {
        public ObservableCollection<string> SoundPaths { get; } = new();
        public override string DisplayName => "Звук";
    }

    public class FlashEffect : TierEffect
    {
        public ObservableCollection<string> ImagePaths { get; } = new();
        public override string DisplayName => "Вспышка (своя картинка)";
    }

    public class DroppedImageFlashEffect : TierEffect
    {
        public override string DisplayName => "Вспышка (картинка из пула)";
    }
}