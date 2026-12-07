using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Travail_Pratique2
{
    [Table("roles", Schema = "entreprise")]
    public class Roles
    {
        [Key]
        [Column("id_role")]
        public int id_role {  get; set; }
        [Column("nom_role")]
        public required string nom_role { get; set; }
    }
}
