using System;
using System.Collections.Generic;
using System.Text;

namespace Gyogyfurdo_lib
{
    public class CsvDataStore : IDataStore
    {
        private readonly Dictionary<int, DataItem> _items = new();
        public CsvDataStore()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "gyogyfurdok.csv");
            foreach (string[] p in File.ReadLines(path, Encoding.UTF8).Skip(1).Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Split(';')))
                _items[int.Parse(p[0])] = new() { Id = int.Parse(p[0]), Nev = p[1].Trim(), Telepules = p[2].Trim(), Irsz = int.Parse(p[3]), Megye = p[4].Trim() };
        
        }

        public IEnumerable<DataItem> GetAll() => _items.Values;
        public DataItem? GetById(int id) => _items.TryGetValue(id, out var item) ? item : null;
        public DataItem Add(DataItemInput input)
        {
            int newId = _items.Count == 0 ? 1 : _items.Keys.Max() + 1;
            DataItem item = new() { Id = newId, Nev = input.Nev, Telepules = input.Telepules, Irsz = input.Irsz, Megye = input.Megye};
            _items[newId] = item;
            return item;
        }
        public bool Update(int id, DataItemInput input)
        {
            if (!_items.ContainsKey(id)) return false;
            _items[id] = new() { Id = id, Nev = input.Nev, Telepules = input.Telepules, Irsz = input.Irsz, Megye = input.Megye };
            return true;
        }
        public bool Delete(int id) => _items.Remove(id);
    }

}

