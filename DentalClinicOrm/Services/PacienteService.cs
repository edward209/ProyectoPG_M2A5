using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DentalClinicOrm.Data;
using DentalClinicOrm.Entities;
using System.Text.RegularExpressions;

namespace DentalClinicOrm.Services
{
    public class PacienteService
    {
        public List<Paciente> GetAll()
        {
            using (var db = new DentalContext())
            {
                return db.Pacientes.OrderBy(x => x.Id).ToList();
            }
        }

        public bool Add(Paciente paciente)
        {
            try
            {
                using (var db = new DentalContext())
                {
                    db.Pacientes.Add(paciente);
                    db.SaveChanges();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Paciente paciente)
        {
            try
            {
                using (var db = new DentalContext())
                {
                    var entity = db.Pacientes.Find(paciente.Id);
                    if (entity == null) return false;

                    entity.Nombre = paciente.Nombre;

                    db.SaveChanges();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                using (var db = new DentalContext())
                {
                    var entity = db.Pacientes.Find(id);
                    if (entity == null) return false;

                    db.Pacientes.Remove(entity);
                    db.SaveChanges();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}



