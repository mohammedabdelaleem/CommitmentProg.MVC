namespace CommitmentsProgramme.Mvc.ViewModels.Admin;


public class ResetPasswordVm
{
  public string UserId { get; set; }
  public string UserName { get; set; }
  public string FullName { get; set; }

  [Required(ErrorMessage = "كلمة المرور الجديدة مطلوبة")]
  [StringLength(100, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل {2} أحرف", MinimumLength = 6)]
  [DataType(DataType.Password)]
  [Display(Name = "كلمة المرور الجديدة")]
  public string NewPassword { get; set; }

  [DataType(DataType.Password)]
  [Display(Name = "تأكيد كلمة المرور")]
  [Compare("NewPassword", ErrorMessage = "كلمة المرور غير متطابقة")]
  public string ConfirmPassword { get; set; }

  [Display(Name = "إجبار تغيير كلمة المرور عند تسجيل الدخول")]
  public bool ForcePasswordChange { get; set; } = true;
}