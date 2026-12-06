using System.IO;
using System.Text.Json;
using Грузинский_сыры.Interfaces;

namespace Грузинский_сыры.Services
{
    // Реализуем ISaveList для нашего TierListDto
    public class JsonSaver : ISaveList<TierListDto>
    {
        public void Save(TierListDto data, string path)
        {
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public TierListDto Load(string path)
        {
            // Обработка частой ошибки из Лабы 1: проверяем, существует ли файл
            if (!File.Exists(path))
                return new TierListDto();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<TierListDto>(json) ?? new TierListDto();
        }
    }
}