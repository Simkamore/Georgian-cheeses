using Грузинский_сыры.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace Грузинский_сыры.Services
{
    public class JsonDataService : IDataService
    {
        private readonly string _filePath = "georgian_tasks.json";

        public void Save(IEnumerable<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

        public List<TaskItem> Load()
        {
            if (!File.Exists(_filePath)) return new List<TaskItem>();
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }
}