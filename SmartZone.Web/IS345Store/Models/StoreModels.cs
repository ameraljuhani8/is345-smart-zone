using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IS345Store.Models
{
    public class usersaccounts
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User name is required")]
        [StringLength(50, ErrorMessage = "User name must be 50 characters or less")]
        public string? name { get; set; }

        // stored encrypted (SHA-256 + Base64 = 44 characters, fits VARCHAR(50))
        public string? pass { get; set; }

        public string? role { get; set; }

        // used only by the Add Admin form, not stored in the database
        [NotMapped]
        [DataType(DataType.Password)]
        [Compare("pass", ErrorMessage = "Passwords do not match")]
        public string? confirmpass { get; set; }
    }

    public class customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name must be 50 characters or less")]
        public string? name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(50, ErrorMessage = "Email must be 50 characters or less")]
        public string? email { get; set; }

        [Required(ErrorMessage = "Job is required")]
        [StringLength(50, ErrorMessage = "Job must be 50 characters or less")]
        public string? job { get; set; }

        public bool married { get; set; }

        [Required(ErrorMessage = "Please select the gender")]
        public string? gender { get; set; }

        public string? location { get; set; }

        // used only by the registration form, not stored in the customer table
        [NotMapped]
        [Required(ErrorMessage = "Password is required")]
        [StringLength(30, MinimumLength = 4, ErrorMessage = "Password must be 4 to 30 characters")]
        [DataType(DataType.Password)]
        public string? pass { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Please confirm the password")]
        [DataType(DataType.Password)]
        [Compare("pass", ErrorMessage = "Passwords do not match")]
        public string? confirmpass { get; set; }
    }

    public class items
    {
        public int Id { get; set; }
        public string? name { get; set; }
        public string? description { get; set; }
        public decimal? price { get; set; }
        public string? discount { get; set; }
        public int? category { get; set; }
        public int? quantity { get; set; }
        public string? imgfile { get; set; }
    }

    public class orders
    {
        public int Id { get; set; }
        public string? custname { get; set; }
        public DateTime orderdate { get; set; }
        public int? total { get; set; }
    }

    public class orderline
    {
        public int id { get; set; }
        public string? itemname { get; set; }
        public int itemquant { get; set; }
        public decimal? itemprice { get; set; }
        public int orderid { get; set; }
    }

    public class buyitems
    {
        public string? Name { get; set; }
        public decimal Price { get; set; }
        public int quant { get; set; }
    }
}
