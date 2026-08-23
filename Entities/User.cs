using System;
using System.ComponentModel.DataAnnotations;

namespace ExpensesTrackerAPIV2.Entities;

public class User
{
    [Key]
    public int Id {get;set;}
    public string Username {get;set;} = string.Empty;
    public string PasswordHash {get;set;} = string.Empty;
    public DateTime CreatedAt {get;set;}
    public DateTime UpdatedAt {get;set;}
}
