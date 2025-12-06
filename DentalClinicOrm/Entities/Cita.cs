using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;


namespace DentalClinicOrm.Entities
{
    public class Cita
    {
        public int Id { get; set; }

        public int PacienteId { get; set; }
        public virtual Paciente Paciente { get; set; }

        public int DentistaId { get; set; }
        public virtual Dentista Dentista { get; set; }

        public int MotivoId { get; set; }
        public virtual Motivo Motivo { get; set; }

        public DateTime FechaHora { get; set; }


        public int DuracionMinutos { get; set; }


        [NotMapped]
        public double DiasRestantes =>
            (FechaHora - DateTime.Now).TotalDays;

        [NotMapped]
        public double HorasRestantes =>
            (FechaHora - DateTime.Now).TotalHours;

        // Estado calculado
        [NotMapped]
        public string Estado
        {
            get
            {
                var ahora = DateTime.Now;
                var fin = FechaHora.AddMinutes(DuracionMinutos);

                if (FechaHora > ahora) return "Vigente";
                if (FechaHora <= ahora && fin > ahora) return "En proceso";
                return "Finalizado";
            }
        }
    }
}


