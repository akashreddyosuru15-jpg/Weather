using System;

namespace Weather.Entity
{
    public class DeleteModifiedUser
    {
        public int Id { get; set; }

        public string LoginId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
       
        public string ContactNumber { get; set; }
        public string Email { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
