using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AppAula.Entidades;


    public class DbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbContext(DbContextOptions<DbContext> options)
            : base(options)
        {
        }

        public DbSet<AppAula.Entidades.Cursos> Cursos { get; set; } = default!;
        public DbSet<AppAula.Entidades.Estudiantes> Estudiantes { get; set; } = default!;
    }
