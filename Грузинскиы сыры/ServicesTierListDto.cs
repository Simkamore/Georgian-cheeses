using System.Collections.Generic;

namespace Грузинский_сыры.Services
{
    public class TierListDto
    {
        public List<string> PoolPaths { get; set; } = new();
        public Dictionary<string, List<string>> TiersData { get; set; } = new();
    }
}