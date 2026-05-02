using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClassLibrary.Models
{
    public class Appdb : DbContext
    {
        public Appdb(DbContextOptions options) :base(options) { }

        public DbSet<UserDetails> userDetails { get; set;}
    }
}
