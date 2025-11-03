using BusinessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface ITshirts
    {
        List<Tshirt> GetTshirts(int id);
        void AddTshirt(Tshirt tshirt);
        void UpdateTshirt(Tshirt tshirt);
        void DeleteTshirt(int id);
    }
}
