using DentalClinicOrm.Data;
using DentalClinicOrm.Entities;
using System.Collections.Generic;
using System.Linq;

namespace DentalClinicOrm.Services
{
    public class DentistaService
    {
        public List<Dentista> GetAll()
        {
            using (var db = new DentalContext())
            {
                return db.Dentistas.OrderBy(d => d.Nombre).ToList();
            }
        }

        public void Add(Dentista dentista)
        {
            using (var db = new DentalContext())
            {
                db.Dentistas.Add(dentista);
                db.SaveChanges();
            }
        }

        public void Update(Dentista dentista)
        {
            using (var db = new DentalContext())
            {
                db.Entry(dentista).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using (var db = new DentalContext())
            {
                var d = db.Dentistas.Find(id);
                if (d != null)
                {
                    db.Dentistas.Remove(d);
                    db.SaveChanges();
                }
            }
        }
    }
}






