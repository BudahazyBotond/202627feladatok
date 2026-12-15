using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VedettAllatok_lib
{
    public interface IDataStore
    {
        IEnumerable<DataItem> GetAll();
        DataItem? GetById(int id);
        DataItem Add(DataItemInput input);
        bool Update(int id, DataItemInput input);
        bool Delete(int id);
    }
}
