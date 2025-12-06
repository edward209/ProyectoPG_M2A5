using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using DentalClinicOrm.Entities;

namespace DentalClinicOrm.Data
{
    public class DentalContext : DbContext
    {
        public DentalContext() : base("name=DentalDB")
        {
        }
    
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Dentista> Dentistas { get; set; }
        public DbSet<Motivo> Motivos { get; set; }
        public DbSet<Cita> Citas { get; set; }
    }
}

