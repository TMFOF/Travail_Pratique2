using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Travail_Pratique2
{
    [Table("projets", Schema = "entreprise")]
    public class Projets
    {
        [Key]
        [Column("id_projet")]
        public int id_projet { get; set; }
        [Column("nom_projet")]
        public required string nom_projet { get; set; }
        [Column("date_debut")]
        public DateTime date_debut { get; set; }
        [Column("date_fin")]
        public DateTime? date_fin { get; set; }
    }
}
