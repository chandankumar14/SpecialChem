using System.ComponentModel.DataAnnotations;
namespace SpecialChem.Models;



public class Geo
{
    [Required]
    public string Lat { get; set; }

    [Required]
    public string Lng { get; set; }
}


public class Address
{
    [Required, StringLength(100)]
    public string Street { get; set; }

    [Required, StringLength(50)]
    public string Suite { get; set; }

    [Required, StringLength(50)]
    public string City { get; set; }

    [Required]
    public string Zipcode { get; set; }

    [Required]
    public Geo Geo { get; set; }
}


public class Company
{
    [Required, StringLength(100)]
    public string Name { get; set; }

    [Required]
    public string CatchPhrase { get; set; }

    [Required]
    public string Bs { get; set; }
}


public class User
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; }

    [Required, StringLength(50)]
    public string Username { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    [Required]
    public Address Address { get; set; }

    [Required, Phone]
    public string Phone { get; set; }

    [Required, Url]
    public string Website { get; set; }

    [Required]
    public Company Company { get; set; }
}
