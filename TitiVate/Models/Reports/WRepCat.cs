// Models/WRepCat.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TitiVat.Models
{
    public class WRepCat
    {
        [Key]
        public int ID { get; set; }
        public string Des { get; set; }   // العربية
        public string EDes { get; set; }  // الإنجليزية
        public bool Active { get; set; }
        public ICollection<WRep> wRep { get; set; }
    }
}