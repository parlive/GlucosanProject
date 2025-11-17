using Glucosan.Core.Domain;
using Glucosan.Core.Domain.Bascool;
using Glucosan.Core.Domain.Remittance;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Glucosan.Data.Context
{

    public class GlucosanContext : IdentityDbContext<GLUser>
    {
        public GlucosanContext(DbContextOptions<GlucosanContext> options): base(options)
        {
        }

        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketMessage> TicketMessages { get; set; }
        public DbSet<TicketType> TicketTypes { get; set; }
        public DbSet<TicketTypeMember> TicketTypeMembers { get; set; }
        public DbSet<GLUserSiteSetting> GLUserSiteSettings { get; set; }

        public DbSet<PhoneBook> PhoneBooks { get; set; }

        public DbSet<RemitMaster> RemitMasters { get; set; }
        public DbSet<Remittance> Remittances { get; set; }

        public DbSet<UnitItem> UnitItems { get; set; }
        public DbSet<TicketUnitItem> TicketUnitItems { get; set; }

        public DbSet<Bascool> Bascools { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            //seed data
            IdentitySeed(builder);
        }
        private void IdentitySeed(ModelBuilder builder)
        {
            //Create Organizations
            builder.Entity<Organization>().HasData(new Organization { Id = 1, OrganizationName = "شرکت گلوکوزان", IPAddress="admin" });
            builder.Entity<Organization>().HasData(new Organization { Id = 2, OrganizationName = "دفتر مرکزی", IPAddress="admin" });
            //Create Units
            builder.Entity<Unit>().HasData(new Unit { Id = 1, OrganizationID=1, UnitName = "IT", IPAddress = "admin" });
            builder.Entity<Unit>().HasData(new Unit { Id = 2, OrganizationID = 1, UnitName = "انبار", IPAddress = "admin" });
            builder.Entity<Unit>().HasData(new Unit { Id = 3, OrganizationID = 1, UnitName = "پروژه", IPAddress = "admin" });
            builder.Entity<Unit>().HasData(new Unit { Id = 4, OrganizationID=1, UnitName = "فنی", IPAddress = "admin" });
            builder.Entity<Unit>().HasData(new Unit { Id = 5, OrganizationID = 1, UnitName = "اداری", IPAddress = "admin" });
            //Create Units
            builder.Entity<TicketType>().HasData(new TicketType { Id = 1, UnitId = 1, TypeTitle = "تلفن", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 2, UnitId = 1, TypeTitle = "نرم افزاری", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 3, UnitId = 1, TypeTitle = "سخت افزاری", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 4, UnitId = 1, TypeTitle = "شبکه و اینترنت", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 5, UnitId = 1, TypeTitle = "دوربین", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 6, UnitId = 1, TypeTitle = "کنترل تردد، آمال پویان", IPAddress = "admin" });
            builder.Entity<TicketType>().HasData(new TicketType { Id = 7, UnitId = 1, TypeTitle = "تحویل (کارتریج ، کیس ، کیبورد، ماوس)", IPAddress = "admin" });




            //Create Admin Roles
            var roles = new GLRole {Id = "1", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "12343"};
            builder.Entity<GLRole>().HasData(roles);
            //Create User Roles
            var rolesUser = new GLRole { Id = "100",Name = "User",NormalizedName = "USER", ConcurrencyStamp = "12398876"};
            builder.Entity<GLRole>().HasData(rolesUser);


            string password = "123";

            //Create Admin 
            var admin = new GLUser { Id = "1", UnitID = 1, UserName = "admin", NormalizedUserName = "ADMIN", Email = "admin@email.com", NormalizedEmail = "admin@email.com", EmailConfirmed = true, FullName = "admin" };
            admin.PasswordHash = new PasswordHasher<GLUser>().HashPassword(admin, password);
            builder.Entity<GLUser>().HasData(admin);
            
            //Create User 
            var user = new GLUser{Id = "100", UnitID = 1, UserName = "user1",NormalizedUserName = "USER1",Email = "user1@email.com",NormalizedEmail = "USER1@EMAIL.COM",EmailConfirmed = true, FullName = "user1" };
            user.PasswordHash = new PasswordHasher<GLUser>().HashPassword(user, password);
            builder.Entity<GLUser>().HasData(user);

            //Join Users To Roles
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string> { RoleId = "1", UserId = "1" });
            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string> { RoleId = "100", UserId = "100" });



            //if Removed Organization or Unit >>Dont Remove AppUser
            builder.Entity<GLUser>()
              .HasOne(b => b.Unit)
              .WithMany(a => a.AppUsers)
              .OnDelete(DeleteBehavior.NoAction);

            //if Removed Organization or Unit >>Dont Remove TicketType
            builder.Entity<TicketType>()
              .HasOne(b => b.Units)
              .WithMany(a => a.TicketTypes)
              .OnDelete(DeleteBehavior.NoAction);


        }

    }


    
}
