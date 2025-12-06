using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DentalClinicOrm.Entities
{
    public class Dentista
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Cita> Citas { get; set; }

        public Dentista()
        {
            Citas = new HashSet<Cita>();
        }
    }
}

