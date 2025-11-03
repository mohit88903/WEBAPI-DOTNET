using BusinessLayer.Interface;
using BusinessLayer.Models;
using DataAcessLayer.ApplicationContext;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services
{
    public class Watchs : IWatchs
    {
        private readonly ApplicationDbContext context;

        public Watchs(ApplicationDbContext context)
        {
            this.context = context;
        }


        public List<Watch> GetWatchs(int id)
        {
            try
            {
                List<Watch> watchs = new List<Watch>();

                var result = this.context.Watchs
                    .Where(x => id == 0 || x.Id == id)
                    .ToList();

                foreach (var item in result)
                {
                    var watchdetails = new Watch
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Price = item.Price,
                        ImageUrl = item.ImageUrl,
                        Stock = item.Stock,
                        Gender = item.Gender,

                    };
                    watchs.Add(watchdetails);
                }

                return watchs;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void AddWatch(Watch watch)
        {
            try
            {
                var newWatch = new DataAcessLayer.Entity.Watch
                {
                    Name = watch.Name,
                    Price = watch.Price,
                    ImageUrl = watch.ImageUrl,
                    Stock = watch.Stock,
                    Gender = watch.Gender,
                };

                context.Watchs.Add(newWatch);
                context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void UpdateWatch(Watch watch)
        {
            try
            {
                var existingWatch = context.Watchs.FirstOrDefault(x => x.Id == watch.Id);
                if (existingWatch != null)
                {
                    existingWatch.Name = watch.Name;
                    existingWatch.Price = watch.Price;
                    existingWatch.ImageUrl = watch.ImageUrl;
                    existingWatch.Stock = watch.Stock;
                    existingWatch.Gender = watch.Gender;



                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void DeleteWatch(int id)
        {
            try
            {
                var watch = context.Watchs.FirstOrDefault(x => x.Id == id);
                if (watch != null)
                {
                    context.Watchs.Remove(watch);
                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }




    }
}
