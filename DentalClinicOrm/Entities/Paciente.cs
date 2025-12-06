using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalClinicOrm.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Cita> Citas { get; set; }

        public Paciente()
        {
            Citas = new HashSet<Cita>();
        }
    }
}

