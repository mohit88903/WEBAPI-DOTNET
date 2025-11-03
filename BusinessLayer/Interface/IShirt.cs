using BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface IShirts
    {
        List<Shirt> GetShirts(int id);
        void AddShirt(Shirt shirt);
        void UpdateShirt(Shirt shirt);
        void DeleteShirt(int id);
    }
}
