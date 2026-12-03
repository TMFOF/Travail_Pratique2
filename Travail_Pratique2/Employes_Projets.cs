using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Travail_Pratique2
{
    [Table("employes_projets", Schema = "entreprise")]
    [PrimaryKey(nameof(id_employe), nameof(id_projet))]
    public class Employes_Projets
    {
        [Key]
        [Column("id_employe")]
        public int id_employe { get; set; }
        [Key]
        [Column("id_projet")]
        public int id_projet { get; set; }
        [Column("id_role")]
        public int id_role { get; set; }
    }
}
