using System;
using BusinessLayer.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Interface
{
    public interface IWatchs
    {
        List<Watch> GetWatchs(int id);
        void AddWatch(Watch watch);
        void UpdateWatch(Watch watch);
        void DeleteWatch(int id);
    }
}
