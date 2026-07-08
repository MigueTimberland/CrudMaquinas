using CrudMaquinas.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace CrudMaquinas.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Maquina> Maquinas { get; set; }
        public DbSet<LogAuditoria> LogsAuditoria { get; set; }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entradas = ChangeTracker.Entries()
                .Where(e => e.Entity is not LogAuditoria &&
                           (e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted))
                .ToList();

            var logs = new List<LogAuditoria>();

            foreach (var entrada in entradas)
            {
                var log = new LogAuditoria
                {
                    Entidad = entrada.Entity.GetType().Name,
                    Accion = entrada.State.ToString(),
                    Fecha = DateTime.Now,
                    Usuario = "Usuario_Sistema", 
                    ValoresNuevos = entrada.State != EntityState.Deleted
                        ? JsonSerializer.Serialize(entrada.CurrentValues.ToObject())
                        : JsonSerializer.Serialize(entrada.OriginalValues.ToObject())
                };
                logs.Add(log);
            }

            if (logs.Any())
            {
                await LogsAuditoria.AddRangeAsync(logs, cancellationToken);
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LogAuditoria>().ToTable("TblGeLogAuditoria");
            modelBuilder.Entity<LogAuditoria>().HasKey(x => x.Id);

            modelBuilder.Entity<Maquina>().ToTable("TblGeMaquina");

            modelBuilder.Entity<Maquina>().HasKey(x => x.Id);

            modelBuilder.Entity<Maquina>().Property(x => x.Codigo).HasMaxLength(20);

            modelBuilder.Entity<Maquina>().Property(x => x.Nombre).HasMaxLength(100);

            modelBuilder.Entity<Maquina>().Property(x => x.Marca).HasMaxLength(100);

            modelBuilder.Entity<Maquina>().Property(x => x.Modelo).HasMaxLength(100);

            modelBuilder.Entity<Maquina>().Property(x => x.Serie).HasMaxLength(100);

            modelBuilder.Entity<Maquina>().Property(x => x.Estado).HasMaxLength(20);

            modelBuilder.Entity<Maquina>().Property(x => x.Ubicacion).HasMaxLength(100);
        }
    }
}