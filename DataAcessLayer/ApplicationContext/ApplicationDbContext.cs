using DataAcessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcessLayer.ApplicationContext
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }


        public virtual DbSet<Shirt> Shirts { get; set; }
        public virtual DbSet<Watch> Watchs { get; set; }
        public virtual DbSet<Tshirt> Tshirts { get; set; }


        protected ApplicationDbContext()
        {

        }
    }
}
