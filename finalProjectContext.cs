using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using finalProject.Models;

namespace finalProject.Data
{
    public class finalProjectContext : DbContext
    {
        public finalProjectContext (DbContextOptions<finalProjectContext> options)
            : base(options)
        {
        }

        public DbSet<finalProject.Models.usersaccounts> usersaccounts { get; set; } = default!;
        public DbSet<finalProject.Models.items> items { get; set; } = default!;
        public DbSet<finalProject.Models.orders> orders { get; set; } = default!;

        public DbSet<finalProject.Models.orderline> orderline { get; set; } = default!;
        public DbSet<finalProject.Models.Favorite> Favorite { get; set; } = default!;

        public DbSet<finalProject.report> report { get; set; } = default!;
    }
}
