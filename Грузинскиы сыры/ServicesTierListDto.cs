using System.Collections.Generic;

namespace Грузинский_сыры.Services
{
    public class TierDto
    {
        public string Label { get; set; } = "";
        public string ColorHex { get; set; } = "#FFFFFF";
        public string SoundPath { get; set; } = "";
        public string FlashImagePath { get; set; } = "";
        public List<string> ImagePaths { get; set; } = new();
    }

    public class TierListDto
    {
        public List<string> PoolPaths { get; set; } = new();
        public List<TierDto> Tiers { get; set; } = new();
    }
}