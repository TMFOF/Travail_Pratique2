using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Travail_Pratique2
{
    internal class PostgreSQLDbContext : DbContext
    {
        public DbSet<Employes> Employes { get; set; }
        public DbSet<Departements> Departements { get; set; }
        public DbSet<Projets> Projets { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Employes_Projets> Employes_Projets { get; set; }

        public static string? MotDePassePostgres =>
            Environment.GetEnvironmentVariable("MotDePasseBD");

        public PostgreSQLDbContext() : base(UsePostgreSqlServerOptions()) { }

        protected static DbContextOptions UsePostgreSqlServerOptions()
        {
            string chaineConnexion = "Host=localhost; Database=postgres; Username=postgres; Password=" + MotDePassePostgres;
            return new DbContextOptionsBuilder().UseNpgsql(chaineConnexion).Options;

        }
    }
}
