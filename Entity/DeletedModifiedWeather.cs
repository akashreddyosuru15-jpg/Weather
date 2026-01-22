using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Weather.Entity
{
    [Table("DeletedModifiedWeathers")]
    public class DeletedModifiedWeather
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DeletedId { get; set; }

        public int WeatherId { get; set; }

        public string Code { get; set; }
        public string Description { get; set; }

        public decimal Humidity { get; set; }
        public decimal Rainfall { get; set; }
        public decimal WindSpeed { get; set; }
        public decimal Temperature { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


        public string DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

    }
}
