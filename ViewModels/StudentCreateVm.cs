using System.ComponentModel.DataAnnotations;

namespace MVC_WebApp.ViewModels;

public class StudentCreateVm
{
    [Required, StringLength(80)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required, StringLength(80)]
    public string CourseNameFull { get; set; } = "";
}
    public string CourseNameShort { get; set; } = "";
}
