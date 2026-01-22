using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Weather.Entity
{
    [Table("DeletedModifiedUnits")]
    public class DeletedModifiedUnit
    {
        [Key]
        public int DeletedId { get; set; }

        public int UnitId { get; set; }
        public string Unit { get; set; }
        public string UnitType { get; set; }
        public string UnitSymbol { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
