using Microsoft.EntityFrameworkCore;
using sociosphere.Models;
using System.Collections.Generic;

namespace sociosphere.Data
{
    public class ApplicationDbContext : DbContext
    {


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<userreg> userregs { get; set; }

        public DbSet<addflat> addflats { get; set; }

        public DbSet<alloteflat> alloteflats { get; set; }

        public DbSet<addcomplaint> addcomplaints { get; set; }

        public DbSet<announcement> announcements { get; set; }

        public DbSet<gatemanagement> gatemanagements { get; set; }

        public DbSet<Notification> Notificationss { get; set; }

        public DbSet<billmanagement> billmanagements { get; set; }

        public DbSet<ContactFormModel> contactForms { get; set; }

        public DbSet<ChatMessage> ChatMessages { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<userreg>()
				.HasKey(u => u.Id);

			modelBuilder.Entity<userreg>()
				.HasIndex(u => u.name)
				.IsUnique();

			modelBuilder.Entity<ChatMessage>()
				.HasOne(m => m.Sender)
				.WithMany()
				.HasForeignKey(m => m.SenderId)
				.HasPrincipalKey(u => u.name)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<ChatMessage>()
				.HasOne(m => m.Receiver)
				.WithMany()
				.HasForeignKey(m => m.ReceiverId)
				.HasPrincipalKey(u => u.name)
				.OnDelete(DeleteBehavior.Restrict);

			// Configure the decimal precision for AmountPay in billmanagement
			modelBuilder.Entity<billmanagement>()
				.Property(b => b.AmountPay)
				.HasPrecision(18, 2);
		}
		}
	}

