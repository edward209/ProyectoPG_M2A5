using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DentalClinicOrm.Entities
{
    public class Motivo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        
        public int DuracionMinimaMinutos { get; set; }

        public virtual ICollection<Cita> Citas { get; set; }

        public Motivo()
        {
            Citas = new HashSet<Cita>();
        }
    }
}

