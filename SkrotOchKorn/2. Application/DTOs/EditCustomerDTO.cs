using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public class EditCustomerDTO
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage="Name needs to be between 4-100 characters.", MinimumLength=4)]
        public string Name { get; set; } = "";

        [Required]
        [StringLength(100, ErrorMessage= "Address needs to be between 3-100 characters.", MinimumLength=3)]
        public string Address { get; set; } = "";

        [Required]
        [Phone]
        [StringLength(35, MinimumLength = 5)]
        public string PhoneNumber { get; set; } = "";
    }
}
