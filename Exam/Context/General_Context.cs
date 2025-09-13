using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Context
{
    public class General_Context : DbContext
    {
        public DbSet<Models.Clase1> Clases => Set<Models.Clase1>();
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data sourceServer=.;Initial catalog=Clase1;user id=sa;password=Alaska2393<>;TrustServerCertificate=True;");
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //  optionsBuilder.UseSqlServer("Server=PC16_LAB1\\SQLEXPRESS;Database=Leccion;User Id=sa;Password=tu_contraseña;TrustServerCertificate=True;");
        //}


    }
}
