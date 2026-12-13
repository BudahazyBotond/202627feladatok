using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VedettAllatok_lib
{
    public class CsvDataStore : IDataStore
    {
        private readonly Dictionary<int, DataItem> _items = new();
        public CsvDataStore()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "vedett.csv");
            foreach (string[] p in File.ReadLines(path, Encoding.UTF8).Skip(1).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Split(";")))
            {
                _items[int.Parse(p[0])] = new DataItem(int.Parse(p[0]), p[1], p[2], int.Parse(p[3]), p[4]);
            }
        }

        public DataItem Add(DataItemInput input)
        {
            int newId = _items.Count == 0 ? 1 : _items.Keys.Max() + 1;
            DataItem item = new DataItem(newId, input.Name, input.Value, input.Year, input.Category);
            _items[newId] = item;
            return item;
        }

        public bool Delete(int id)
        {
            return _items.Remove(id);
        }

        public IEnumerable<DataItem> GetAll()
        {
            return _items.Values;
        }

        public DataItem? GetById(int id)
        {
            return _items.TryGetValue(id, out var item) ? item : null;
        }

        public bool Update(int id, DataItemInput input)
        {
            if (!_items.ContainsKey(id)) return false;
            _items[id] = new DataItem(id, input.Name, input.Value, input.Year, input.Category);
            return true;
        }
    }
}
