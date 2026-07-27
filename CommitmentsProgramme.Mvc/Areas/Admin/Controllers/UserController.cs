using CommitmentsProgramme.Mvc.ViewModels.Admin;

namespace CommitmentsProgramme.Mvc.Areas.Admin.Controllers;

[Area(DefaultRoles.Admin)]
[Authorize(Roles = DefaultRoles.Admin)]
public class UserController : Controller
{
  private readonly UserManager<ApplicationUser> _userManager;
  private readonly SignInManager<ApplicationUser> _signInManager;
  private readonly RoleManager<ApplicationRole> _roleManager;
  private readonly ILogger<UserController> _logger;

  public UserController(
      UserManager<ApplicationUser> userManager,
      SignInManager<ApplicationUser> signInManager,
      RoleManager<ApplicationRole> roleManager,
      ILogger<UserController> logger)
  {
    _userManager = userManager;
    _signInManager = signInManager;
    _roleManager = roleManager;
    _logger = logger;
  }

  // ============================================================
  // INDEX - List all users with filters
  // ============================================================
  // ============================================================
  // INDEX - List all users with filters
  // ============================================================
  public async Task<IActionResult> Index(
      string searchTerm = null,
      string roleFilter = null,
      string statusFilter = null,
      int page = 1,
      int pageSize = 10,
      CancellationToken cancellationToken = default)
  {
    var query = _userManager.Users
        .Where(x => x.Id != User.GetUserId() && x.Id != DefaultUsers.DummyUserId)
        .AsQueryable();

    // Apply search filter
    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
      searchTerm = searchTerm.Trim();
      query = query.Where(x =>
          x.UserName.Contains(searchTerm) ||
          x.Email.Contains(searchTerm) ||
          x.PhoneNumber.Contains(searchTerm) ||
          (x.FullName != null && x.FullName.Contains(searchTerm)));
    }

    // Apply status filter
    if (!string.IsNullOrWhiteSpace(statusFilter))
    {
      if (statusFilter == "Active")
      {
        query = query.Where(x => x.LockoutEnd == null || x.LockoutEnd < DateTime.UtcNow);
      }
      else if (statusFilter == "Inactive")
      {
        query = query.Where(x => x.LockoutEnd != null && x.LockoutEnd > DateTime.UtcNow);
      }
      else if (statusFilter == "Disabled")
      {
        query = query.Where(x => x.IsDisabled);
      }
    }

    if (!string.IsNullOrWhiteSpace(roleFilter))
    {
      var usersInRole = await _userManager.GetUsersInRoleAsync(roleFilter);
      var userIds = usersInRole.Select(u => u.Id).ToList();
      query = query.Where(x => userIds.Contains(x.Id));
    }

    // Get total count for pagination
    var totalCount = await query.CountAsync(cancellationToken);

    // Apply pagination
    var users = await query
        .OrderBy(x => x.UserName)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);

    // Build view model
    var model = new List<UserRolesVm>();
    foreach (var user in users)
    {
      var userRoles = await _userManager.GetRolesAsync(user);
      model.Add(new UserRolesVm
      {
        User = user,
        UserRoles = userRoles.ToList()
      });
    }

    // Get all roles for filter dropdown
    var allRoles = await _roleManager.Roles.ToListAsync(cancellationToken);

    // Prepare view data
    ViewBag.AllRoles = allRoles;
    ViewBag.SearchTerm = searchTerm;
    ViewBag.RoleFilter = roleFilter;
    ViewBag.StatusFilter = statusFilter;
    ViewBag.CurrentPage = page;
    ViewBag.PageSize = pageSize;
    ViewBag.TotalCount = totalCount;
    ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
    ViewBag.RoleSelectList = allRoles.Select(r => new SelectListItem
    {
      Value = r.Name,
      Text = r.Name
    }).ToList();

    return View(model);
  }

  // ============================================================
  // CREATE USER
  // ============================================================
  [HttpGet]
  public async Task<IActionResult> Create()
  {
    var model = new CreateUserVm
    {
      AvailableRoles = await GetAvailableRoles()
    };
    return View(model);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(CreateUserVm model)
  {
    if (ModelState.IsValid)
    {
      // Check if user already exists
      var existingUser = await _userManager.FindByEmailAsync(model.Email);
      if (existingUser != null)
      {
        ModelState.AddModelError("Email", "هذا البريد الإلكتروني مستخدم بالفعل");
        model.AvailableRoles = await GetAvailableRoles();
        return View(model);
      }

      existingUser = await _userManager.FindByNameAsync(model.UserName);
      if (existingUser != null)
      {
        ModelState.AddModelError("UserName", "اسم المستخدم مستخدم بالفعل");
        model.AvailableRoles = await GetAvailableRoles();
        return View(model);
      }

      // Create new user
      var user = new ApplicationUser
      {
        UserName = model.UserName,
        Email = model.Email,
        PhoneNumber = model.PhoneNumber,
        FullName = model.FullName,
        EmailConfirmed = true,
        PhoneNumberConfirmed = true,
        IsDisabled = false,
        CreatedAt = DateTime.UtcNow,
        CreatedBy = User.GetUserFullname()
      };

      var result = await _userManager.CreateAsync(user, model.Password);

      if (result.Succeeded)
      {
        // Assign roles
        if (model.SelectedRoles != null && model.SelectedRoles.Any())
        {
          await _userManager.AddToRolesAsync(user, model.SelectedRoles);
        }

        // Force password change on next login if requested
        if (model.ForcePasswordChange)
        {
          await _userManager.SetAuthenticationTokenAsync(
              user,
              "Default",
              "ForcePasswordChange",
              "true");
        }

        _logger.LogInformation($"User {model.UserName} created by {User.GetUserFullname()}");
        TempData["success"] = "تم إنشاء المستخدم بنجاح";
        return RedirectToAction(nameof(Index));
      }

      foreach (var error in result.Errors)
      {
        ModelState.AddModelError("", error.Description);
      }
    }

    model.AvailableRoles = await GetAvailableRoles();
    return View(model);
  }

  // ============================================================
  // EDIT USER
  // ============================================================
  [HttpGet]
  public async Task<IActionResult> Edit(string id)
  {
    if (string.IsNullOrEmpty(id))
      return NotFound();

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return NotFound();

    var userRoles = await _userManager.GetRolesAsync(user);
    var allRoles = await _roleManager.Roles.ToListAsync();

    var model = new EditUserVm
    {
      Id = user.Id,
      UserName = user.UserName,
      Email = user.Email,
      PhoneNumber = user.PhoneNumber,
      FullName = user.FullName,
      
      IsDisabled = user.IsDisabled,
      SelectedRoles = userRoles.ToList(),
      AvailableRoles = allRoles.Select(r => new SelectListItem
      {
        Value = r.Name,
        Text = r.Name,
        Selected = userRoles.Contains(r.Name)
      }).ToList()
    };

    return View(model);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(EditUserVm model)
  {
    if (ModelState.IsValid)
    {
      var user = await _userManager.FindByIdAsync(model.Id);
      if (user == null)
        return NotFound();

      // Update basic info
      user.UserName = model.UserName;
      user.Email = model.Email;
      user.PhoneNumber = model.PhoneNumber;
      user.FullName = model.FullName;
      user.IsDisabled = model.IsDisabled;
      user.UpdatedAt = DateTime.UtcNow;
      user.UpdatedBy = User.GetUserFullname();

      var result = await _userManager.UpdateAsync(user);
      if (result.Succeeded)
      {
        // Update roles
        var currentRoles = await _userManager.GetRolesAsync(user);
        var rolesToAdd = model.SelectedRoles.Except(currentRoles).ToList();
        var rolesToRemove = currentRoles.Except(model.SelectedRoles).ToList();

        if (rolesToRemove.Any())
        {
          await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        }
        if (rolesToAdd.Any())
        {
          await _userManager.AddToRolesAsync(user, rolesToAdd);
        }

        _logger.LogInformation($"User {model.UserName} updated by {User.GetUserFullname()}");
        TempData["success"] = "تم تحديث المستخدم بنجاح";
        return RedirectToAction(nameof(Index));
      }

      foreach (var error in result.Errors)
      {
        ModelState.AddModelError("", error.Description);
      }
    }

    model.AvailableRoles = (await _roleManager.Roles.ToListAsync())
        .Select(r => new SelectListItem
        {
          Value = r.Name,
          Text = r.Name,
          Selected = model.SelectedRoles.Contains(r.Name)
        }).ToList();

    return View(model);
  }

  // ============================================================
  // DELETE USER (Soft Delete)
  // ============================================================
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Delete(string id)
  {
    if (string.IsNullOrEmpty(id))
      return Json(new { success = false, message = Messages.ItemNotFound });

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return Json(new { success = false, message = Messages.ItemNotFound });

    try
    {
      // Soft delete - just disable
      user.IsDisabled = true;
      user.LockoutEnd = DateTime.UtcNow.AddYears(100); // Effectively lock forever
      user.UpdatedAt = DateTime.UtcNow;
      user.UpdatedBy = User.GetUserFullname();

      await _userManager.UpdateAsync(user);
      await _signInManager.RefreshSignInAsync(user);

      _logger.LogInformation($"User {user.UserName} disabled by {User.GetUserFullname()}");
      return Json(new { success = true, message = Messages.SuccessRemoveItem });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Failed to disable user {user.UserName}");
      return Json(new { success = false, message = Messages.ErrorRemoveItem });
    }
  }

  // ============================================================
  // PERMANENT DELETE (Hard Delete)
  // ============================================================
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> PermanentDelete(string id)
  {
    if (string.IsNullOrEmpty(id))
      return Json(new { success = false, message = Messages.ItemNotFound });

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return Json(new { success = false, message = Messages.ItemNotFound });

    try
    {
      var result = await _userManager.DeleteAsync(user);
      if (result.Succeeded)
      {
        _logger.LogInformation($"User {user.UserName} permanently deleted by {User.GetUserFullname()}");
        return Json(new { success = true, message = "تم حذف المستخدم نهائياً" });
      }

      return Json(new { success = false, message = "حدث خطأ أثناء حذف المستخدم" });
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, $"Failed to delete user {user.UserName}");
      return Json(new { success = false, message = Messages.ErrorRemoveItem });
    }
  }

  // ============================================================
  // LOCK / UNLOCK USER
  // ============================================================
  public async Task<IActionResult> LockUnlock(string id)
  {
    if (string.IsNullOrEmpty(id))
      return NotFound();

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return NotFound();

    if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
    {
      // Unlock
      user.LockoutEnd = DateTime.UtcNow;
      user.AccessFailedCount = 0;
      TempData["success"] = "تم فتح حساب المستخدم";
    }
    else
    {
      // Lock
      user.LockoutEnd = DateTime.UtcNow.AddYears(100);
      TempData["success"] = "تم قفل حساب المستخدم";
    }

    user.UpdatedAt = DateTime.UtcNow;
    user.UpdatedBy = User.GetUserFullname();
    await _userManager.UpdateAsync(user);
    await _signInManager.RefreshSignInAsync(user);

    _logger.LogInformation($"User {user.UserName} lock status toggled by {User.GetUserFullname()}");
    return RedirectToAction(nameof(Index));
  }

  // ============================================================
  // RESET PASSWORD
  // ============================================================
  [HttpGet]
  public async Task<IActionResult> ResetPassword(string id)
  {
    if (string.IsNullOrEmpty(id))
      return NotFound();

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return NotFound();

    var model = new ResetPasswordVm
    {
      UserId = user.Id,
      UserName = user.UserName
    };

    return View(model);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> ResetPassword(ResetPasswordVm model)
  {
    if (!ModelState.IsValid)
      return View(model);

    var user = await _userManager.FindByIdAsync(model.UserId);
    if (user == null)
      return NotFound();

    // Remove existing password
    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
    var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

    if (result.Succeeded)
    {
      // Force password change on next login if requested
      if (model.ForcePasswordChange)
      {
        await _userManager.SetAuthenticationTokenAsync(
            user,
            "Default",
            "ForcePasswordChange",
            "true");
      }

      // Unlock if was locked
      if (user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow)
      {
        user.LockoutEnd = DateTime.UtcNow;
        user.AccessFailedCount = 0;
        await _userManager.UpdateAsync(user);
      }

      // Force sign out if user is currently logged in
      await _signInManager.RefreshSignInAsync(user);

      _logger.LogInformation($"Password reset for user {user.UserName} by {User.GetUserFullname()}");
      TempData["success"] = "تم إعادة تعيين كلمة المرور بنجاح";
      return RedirectToAction(nameof(Index));
    }

    foreach (var error in result.Errors)
    {
      ModelState.AddModelError("", error.Description);
    }

    return View(model);
  }

  // ============================================================
  // UNLOCK FAILED LOGIN ATTEMPTS
  // ============================================================
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> UnlockUser(string id)
  {
    if (string.IsNullOrEmpty(id))
      return Json(new { success = false, message = Messages.ItemNotFound });

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return Json(new { success = false, message = Messages.ItemNotFound });

    user.LockoutEnd = DateTime.UtcNow;
    user.AccessFailedCount = 0;
    user.UpdatedAt = DateTime.UtcNow;
    user.UpdatedBy = User.GetUserFullname();

    await _userManager.UpdateAsync(user);
    await _signInManager.RefreshSignInAsync(user);

    _logger.LogInformation($"User {user.UserName} unlocked by {User.GetUserFullname()}");
    return Json(new { success = true, message = "تم فتح حساب المستخدم" });
  }

  // ============================================================
  // FORCE LOGOUT
  // ============================================================
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> ForceLogout(string id)
  {
    if (string.IsNullOrEmpty(id))
      return Json(new { success = false, message = Messages.ItemNotFound });

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return Json(new { success = false, message = Messages.ItemNotFound });

    // Update security stamp to invalidate all current sessions
    await _userManager.UpdateSecurityStampAsync(user);

    // If user is the current user, sign them out
    if (User.GetUserId() == id)
    {
      await _signInManager.SignOutAsync();
      _logger.LogWarning($"User {user.UserName} forced their own logout");
      return Json(new { success = true, redirect = "/Auth/Login" });
    }

    _logger.LogInformation($"User {user.UserName} forced logout by {User.GetUserFullname()}");
    return Json(new { success = true, message = "تم تسجيل خروج المستخدم" });
  }

  // ============================================================
  // UPDATE USER ROLE (Toggle)
  // ============================================================
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> UpdateUserRole(UserRoleRequestVm request)
  {
    if (string.IsNullOrEmpty(request.UserId) || string.IsNullOrEmpty(request.RoleName))
    {
      TempData["error"] = "بيانات غير صالحة";
      return RedirectToAction(nameof(Index));
    }

    var user = await _userManager.FindByIdAsync(request.UserId);
    if (user == null)
    {
      TempData["error"] = Messages.ItemNotFound;
      return RedirectToAction(nameof(Index));
    }

    var isInRole = await _userManager.IsInRoleAsync(user, request.RoleName);

    if (isInRole)
    {
      // Remove from role
      await _userManager.RemoveFromRoleAsync(user, request.RoleName);
      TempData["success"] = $"تم إزالة دور {request.RoleName} من المستخدم";
    }
    else
    {
      // Add to role
      await _userManager.AddToRoleAsync(user, request.RoleName);
      TempData["success"] = $"تم إضافة دور {request.RoleName} للمستخدم";
    }

    _logger.LogInformation($"User {user.UserName} role {request.RoleName} toggled by {User.GetUserFullname()}");
    return RedirectToAction(nameof(Index));
  }

  // ============================================================
  // GET USER DETAILS (for modal)
  // ============================================================
  [HttpGet]
  public async Task<IActionResult> GetUserDetails(string id)
  {
    if (string.IsNullOrEmpty(id))
      return Json(new { success = false, message = Messages.ItemNotFound });

    var user = await _userManager.FindByIdAsync(id);
    if (user == null)
      return Json(new { success = false, message = Messages.ItemNotFound });

    var roles = await _userManager.GetRolesAsync(user);
    var isLocked = user.LockoutEnd != null && user.LockoutEnd > DateTime.UtcNow;

    return Json(new
    {
      success = true,
      user = new
      {
        id = user.Id,
        userName = user.UserName,
        email = user.Email,
        phoneNumber = user.PhoneNumber,
        fullName = user.FullName,
        roles = string.Join("، ", roles),
        isDisabled = user.IsDisabled,
        isLocked = isLocked,
        lockoutEnd = isLocked ? user.LockoutEnd?.ToString("yyyy-MM-dd HH:mm") : null,
        createdDate = user.CreatedAt?.ToString("yyyy-MM-dd HH:mm"),
        createdBy = user.CreatedBy,
        updatedDate = user.UpdatedAt?.ToString("yyyy-MM-dd HH:mm"),
        updatedBy = user.UpdatedBy
      }
    });
  }

  // ============================================================
  // HELPERS
  // ============================================================
  private async Task<List<SelectListItem>> GetAvailableRoles()
  {
    var roles = await _roleManager.Roles.ToListAsync();
    return roles.Select(r => new SelectListItem
    {
      Value = r.Name,
      Text = r.Name
    }).ToList();
  }
}