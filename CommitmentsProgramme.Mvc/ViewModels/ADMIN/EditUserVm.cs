namespace CommitmentsProgramme.Mvc.ViewModels.Admin;

public class EditUserVm
{
  public string Id { get; set; }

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

  [Display(Name = "الاسم الأول")]
  public string FullName { get; set; }


  [Display(Name = "الصلاحيات")]
  public List<string> SelectedRoles { get; set; } = new();

  [Display(Name = "الصلاحيات المتاحة")]
  public List<SelectListItem> AvailableRoles { get; set; } = new();

  [Display(Name = "معطل")]
  public bool IsDisabled { get; set; }
}