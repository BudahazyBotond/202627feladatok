using System;
using System.Collections.Generic;
using System.Text;

namespace Gyogyfurdo_lib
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
