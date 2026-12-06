using Грузинский_сыры.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Грузинский_сыры.Services
{
    public interface IDataService
    {
        void Save(IEnumerable<TaskItem> tasks);
        List<TaskItem> Load();
    }
}