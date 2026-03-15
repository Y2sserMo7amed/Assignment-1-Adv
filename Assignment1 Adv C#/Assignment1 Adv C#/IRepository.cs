using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1_Adv_C_
{
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        void Remove(int id);
    }   
}
