namespace CommitmentsProgramme.Mvc.ViewModels.Admin;

public class CreateUserVm
{
  [Required(ErrorMessage = "اسم المستخدم مطلوب")]
  [Display(Name = "اسم المستخدم")]
  public string UserName { get; set; }

  [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
  [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
  [Display(Name = "البريد الإلكتروني")]
  public string Email { get; set; }

  [Required(ErrorMessage = "رقم الهاتف مطلوب")]
  [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
  [Display(Name = "رقم الهاتف")]
  public string PhoneNumber { get; set; }

  [Display(Name = "الاسم ")]
  public string FullName { get; set; }


  [Required(ErrorMessage = "كلمة المرور مطلوبة")]
  [StringLength(100, ErrorMessage = "كلمة المرور يجب أن تكون على الأقل {2} أحرف", MinimumLength = 6)]
  [DataType(DataType.Password)]
  [Display(Name = "كلمة المرور")]
  public string Password { get; set; }

  [DataType(DataType.Password)]
  [Display(Name = "تأكيد كلمة المرور")]
  [Compare("Password", ErrorMessage = "كلمة المرور غير متطابقة")]
  public string ConfirmPassword { get; set; }

  [Display(Name = "الصلاحيات")]
  public List<string> SelectedRoles { get; set; } = new();

  [Display(Name = "الصلاحيات المتاحة")]
  public List<SelectListItem> AvailableRoles { get; set; } = new();

  [Display(Name = "إجبار تغيير كلمة المرور عند تسجيل الدخول")]
  public bool ForcePasswordChange { get; set; } = true;
}
