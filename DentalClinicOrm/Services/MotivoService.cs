using DentalClinicOrm.Data;
using DentalClinicOrm.Entities;
using System.Collections.Generic;
using System.Linq;

namespace DentalClinicOrm.Services
{
    public class MotivoService
    {
        public List<Motivo> GetAll()
        {
            using (var db = new DentalContext())
            {
                return db.Motivos.OrderBy(m => m.Nombre).ToList();
            }
        }

        public Motivo Get(int id)
        {
            using (var db = new DentalContext())
            {
                return db.Motivos.Find(id);
            }
        }

        public void Add(Motivo motivo)
        {
            using (var db = new DentalContext())
            {
                db.Motivos.Add(motivo);
                db.SaveChanges();
            }
        }

        public void Update(Motivo motivo)
        {
            using (var db = new DentalContext())
            {
                db.Entry(motivo).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var db = new DentalContext())
            {
                var motivo = db.Motivos.Find(id);
                if (motivo != null)
                {
                    db.Motivos.Remove(motivo);
                    db.SaveChanges();
                }
            }
        }
    }
}















