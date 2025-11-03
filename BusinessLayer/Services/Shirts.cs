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
    public class Shirts : IShirts
    {
        private readonly ApplicationDbContext context;

        public Shirts(ApplicationDbContext context)
        {
            this.context = context;
        }


        public List<Shirt> GetShirts(int id)
        {
            try
            {
                List<Shirt> shirts = new List<Shirt>();

                var result = this.context.Shirts
                    .Where(x => id == 0 || x.Id == id)
                    .ToList();

                foreach (var item in result)
                {
                    var  shirtdetails = new Shirt
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Size = item.Size,
                        Price = item.Price,
                        ImageUrl = item.ImageUrl,
                        Stock = item.Stock,
                        Gender = item.Gender,

                    };
                    shirts.Add(shirtdetails);
                }

                return shirts;
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void AddShirt(Shirt shirt)
        {
            try
            {
                var newShirt = new DataAcessLayer.Entity.Shirt
                {
                    Name = shirt.Name,
                    Size = shirt.Size,
                    Price = shirt.Price,
                    ImageUrl = shirt.ImageUrl,
                    Stock = shirt.Stock,
                    Gender = shirt.Gender,
                };

                context.Shirts.Add(newShirt);
                context.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void UpdateShirt(Shirt shirt)
        {
            try
            {
                var existingShirt = context.Shirts.FirstOrDefault(x => x.Id == shirt.Id);
                if (existingShirt != null)
                {
                    existingShirt.Name = shirt.Name;
                    existingShirt.Size = shirt.Size;
                    existingShirt.Price = shirt.Price;
                    existingShirt.ImageUrl = shirt.ImageUrl;
                    existingShirt.Stock = shirt.Stock;
                    existingShirt.Gender = shirt.Gender;



                    context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public void DeleteShirt(int id)
        {
            try
            {
                var shirt = context.Shirts.FirstOrDefault(x => x.Id == id);
                if (shirt != null)
                {
                    context.Shirts.Remove(shirt);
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
