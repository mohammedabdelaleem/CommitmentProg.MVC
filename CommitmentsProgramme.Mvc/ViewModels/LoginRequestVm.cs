

namespace CommitmentsProgramme.Mvc.ViewModels;

public class LoginRequestVm
{
  [Required(ErrorMessage = "{0} مطلوب")]
  [Display(Name = "اسم المستخدم")]
  public string Username { get; set; } = string.Empty;

  [Required(ErrorMessage = "{0} مطلوب")]
  [RegularExpression(
      RegexPatterns.Password,
      ErrorMessage = "كلمة المرور غير صحيحة")]
  [DataType(DataType.Password)]
  [Display(Name = "كلمة المرور")]
  public string Password { get; set; } = string.Empty;

  [Display(Name = "تذكرني")]
  public bool RememberMe { get; set; }

}

