using System;
using System.ComponentModel.DataAnnotations;

namespace ExpensesTrackerAPIV2.DTOs;

public class SignInUserDTO
{
    [Required]
    public string Username {get;set;} = string.Empty;
    [Required]
    public string Password {get;set;} = string.Empty;
}
