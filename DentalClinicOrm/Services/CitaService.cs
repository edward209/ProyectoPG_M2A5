using DentalClinicOrm.Data;
using DentalClinicOrm.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DentalClinicOrm.Services
{
    public class CitaService
    {
        public List<Paciente> GetPacientes()
        {
            using (var db = new DentalContext())
            {
                return db.Pacientes.OrderBy(p => p.Nombre).ToList();
            }
        }

        public List<Dentista> GetDentistas()
        {
            using (var db = new DentalContext())
            {
                return db.Dentistas.OrderBy(d => d.Nombre).ToList();
            }
        }

        public List<Motivo> GetMotivos()
        {
            using (var db = new DentalContext())
            {
                return db.Motivos.OrderBy(m => m.Nombre).ToList();
            }
        }

        public List<Cita> GetAll()
        {
            using (var db = new DentalContext())
            {
                return db.Citas
                    .Include(c => c.Paciente)
                    .Include(c => c.Dentista)
                    .Include(c => c.Motivo)
                    .OrderBy(c => c.FechaHora)
                    .ToList();
            }
        }

        public bool HayChoque(Cita nueva)
        {
            using (var db = new DentalContext())
            {

                var citas = db.Citas
                    .Where(c => c.DentistaId == nueva.DentistaId && c.Id != nueva.Id)
                    .ToList();

                DateTime inicioNueva = nueva.FechaHora;
                DateTime finNueva = nueva.FechaHora.AddMinutes(nueva.DuracionMinutos);

                foreach (var c in citas)
                {
                    DateTime inicioExistente = c.FechaHora;
                    DateTime finExistente = c.FechaHora.AddMinutes(c.DuracionMinutos);


                    if (inicioNueva < finExistente && inicioExistente < finNueva)
                    {
                        return true; 
                    }
                }

                return false; 
            }
        }

        public bool Add(Cita nueva, out string mensaje)
        {
            using (var db = new DentalContext())
            {
                if (HayChoque(nueva))
                {
                    mensaje = "⚠️ Hay un choque de horario con otra cita del mismo dentista.";
                    return false;
                }

                db.Citas.Add(nueva);
                db.SaveChanges();

                mensaje = "Cita registrada correctamente.";
                return true;
            }
        }

        public bool Update(Cita cita, out string mensaje)
        {
            using (var db = new DentalContext())
            {
                if (HayChoque(cita))
                {
                    mensaje = "⚠️ Hay un choque de horario con otra cita del mismo dentista.";
                    return false;
                }

                var entity = db.Citas.Find(cita.Id);
                if (entity == null)
                {
                    mensaje = "La cita no existe.";
                    return false;
                }

                entity.PacienteId = cita.PacienteId;
                entity.DentistaId = cita.DentistaId;
                entity.MotivoId = cita.MotivoId;
                entity.FechaHora = cita.FechaHora;
                entity.DuracionMinutos = cita.DuracionMinutos;

                db.SaveChanges();

                mensaje = "Cita actualizada correctamente.";
                return true;
            }
        }


        public bool Delete(int id)
        {
            using (var db = new DentalContext())
            {
                var cita = db.Citas.Find(id);
                if (cita == null) return false;

                db.Citas.Remove(cita);
                db.SaveChanges();

                return true;
            }
        }
    }
}





