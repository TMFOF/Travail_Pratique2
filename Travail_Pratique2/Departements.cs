using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Travail_Pratique2
{
    [Table("departements", Schema = "entreprise")]
    public class Departements
    {
        [Key]
        [Column("id_departement")]
        public int id_departement { get; set; }
        [Column("nom_departement")]
        public string nom_departement { get; set; }
    }
}
