using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Travail_Pratique2
{
    [Table("employes", Schema = "entreprise")]
    public class Employes
    {
        [Key]
        [Column("id_employe")]
        public int id_employe { get; set; }

        [Column("prenom")]
        public required string prenom { get; set; }

        [Column("nom")]
        public required string nom { get; set; }

        [Column("date_embauche")]
        public DateTime date_embauche { get; set; }

        [Column("date_fin_emploi")]
        public DateTime? date_fin { get; set; }

        [Column("id_departement")]
        public int? id_departement { get; set; }

        [ForeignKey("id_departement")]
        public virtual Departements? departement { get; set; }

        [Column("salaire")]
        public decimal? salaire { get; set; }

        public ICollection<Employes_Projets> Employes_Projets { get; set; } = new List<Employes_Projets>();
    }
}
