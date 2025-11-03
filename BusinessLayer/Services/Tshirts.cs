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
    public class Tshirts : ITshirts
    {
        private readonly ApplicationDbContext context;

        public Tshirts(ApplicationDbContext context)
        {
            this.context = context;
        }


        public List<Tshirt> GetTshirts(int id)
        {
            try
            {
                List<Tshirt> tshirts = new List<Tshirt>();

                var result = this.context.Tshirts
                    .Where(x => id == 0 || x.Id == id)
                    .ToList();

                foreach (var item in result)
                {
                    var tshirtdetails = new Tshirt
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Size = item.Size,
                        Price = item.Price,
                        ImageUrl = item.ImageUrl,
                        Stock = item.Stock,
                        Gender = item.Gender,

                    };
                    tshirts.Add(tshirtdetails);
                }

                return tshirts;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void AddTshirt(Tshirt tshirt)
        {
            try
            {
                var newTshirt = new DataAcessLayer.Entity.Tshirt
                {
                    Name = tshirt.Name,
                    Size = tshirt.Size,
                    Price = tshirt.Price,
                    ImageUrl = tshirt.ImageUrl,
                    Stock = tshirt.Stock,
                    Gender = tshirt.Gender,
                };

                context.Tshirts.Add(newTshirt);
                context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void UpdateTshirt(Tshirt tshirt)
        {
            try
            {
                var existingTshirt = context.Tshirts.FirstOrDefault(x => x.Id == tshirt.Id);
                if (existingTshirt != null)
                {
                    existingTshirt.Name = tshirt.Name;
                    existingTshirt.Size = tshirt.Size;
                    existingTshirt.Price = tshirt.Price;
                    existingTshirt.ImageUrl = tshirt.ImageUrl;
                    existingTshirt.Stock = tshirt.Stock;
                    existingTshirt.Gender = tshirt.Gender;



                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void DeleteTshirt(int id)
        {
            try
            {
                var tshirt = context.Tshirts.FirstOrDefault(x => x.Id == id);
                if (tshirt != null)
                {
                    context.Tshirts.Remove(tshirt);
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
