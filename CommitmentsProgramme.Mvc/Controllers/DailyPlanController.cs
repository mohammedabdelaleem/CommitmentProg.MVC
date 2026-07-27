using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlToOpenXml;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Text.RegularExpressions;

namespace CommitmentsProgramme.Mvc.Controllers;

[Authorize(Roles = DefaultRoles.DailyPlanner)]
public class DailyPlanController(
    IDailyPlanService dailyPlanService,
    IUnitOfWork unitOfWork,
    IDashboardService dashboardService,
    ICalendarService calendarService,
    ICompositeViewEngine viewEngine,
    ITempDataProvider tempDataProvider,
    IDraftService draftService) : Controller
{
  private readonly IDailyPlanService _dailyPlanService = dailyPlanService;
  private readonly IUnitOfWork _unitOfWork = unitOfWork;
  private readonly IDashboardService _dashboardService = dashboardService;
  private readonly ICalendarService _calendarService = calendarService;

  private readonly ICompositeViewEngine _viewEngine = viewEngine;
  private readonly ITempDataProvider _tempDataProvider = tempDataProvider;
  private readonly IDraftService _draftService = draftService;

  [HttpGet]
  public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
  {
    var vm = await _dashboardService.PrepareVm(cancellationToken);

    vm.DashboardActionsPartial =
        "~/Views/DailyPlan/_DashboardActions.cshtml";

    return View(
        "~/Views/Shared/_Dashboard.cshtml",
        vm);
  }

  
  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  public async Task<IActionResult> Index(CancellationToken cancellationToken)
  {
    var request = new DailyPlanRequestVM
    {
      Date = DateOnly.FromDateTime(DateTime.Today)
    };

    var vm = await _dailyPlanService.GetDetailsAsync(
        request,
        cancellationToken);

    ViewData["CurrentPlanDate"] = vm.PlanDate;

    // ADD THESE FOR THE SWAP BUTTON
    ViewBag.CurrentPlanId = vm.Id;
    ViewBag.IsInsideFirst = vm.IsInsideFirst;

    ViewBag.ResetCalendar =
        TempData["ResetCalendar"] != null;

    return View(vm);
  }

  // ============================================================
  // DETAILS
  // ============================================================

  [HttpGet]
  public async Task<IActionResult> Details(
      DailyPlanRequestVM requestVM,
      CancellationToken cancellationToken = default)
  {
    DailyPlanDetailsVm vm;

    if (requestVM.Id > 0)
    {
      vm = await _dailyPlanService.GetDetailsAsync(requestVM, cancellationToken);
    }
    else if (requestVM.Date is not null)
    {
      vm = await _dailyPlanService.GetDetailsAsync(requestVM, cancellationToken);
      vm.PlanDate = requestVM.Date.Value;
    }
    else
    {
      // Default to today if no parameters provided
      vm = new DailyPlanDetailsVm
      {
        PlanDate = DateOnly.FromDateTime(DateTime.Today)
      };
    }

    ViewData["CurrentPlanDate"] = vm.PlanDate;

    // ADD THESE FOR THE SWAP BUTTON
    ViewBag.CurrentPlanId = vm.Id;
    ViewBag.IsInsideFirst = vm.IsInsideFirst;


    return View(vm);
  }

  // ============================================================
  // PRINT
  // ============================================================

  [HttpGet]
  public async Task<IActionResult> Print(
      DailyPlanRequestVM requestVM,
      CancellationToken cancellationToken = default)
  {
    var vm = await _dailyPlanService.GetForPrintAsync(requestVM, cancellationToken);
    return View(vm);
  }

  // ============================================================
  // CREATE / EDIT
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> Create(
    int? id,
    DateOnly? date,
    CancellationToken cancellationToken)
  {
    DailyPlanVm vm;

    if (id is not null)
    {
      vm = await _dailyPlanService.GetForEditAsync(id.Value, cancellationToken);
    }
    else if (date is not null)
    {
      var dailyPlan = await _unitOfWork.DailyPlans.GetAsync(
          x => x.PlanDate == date,
          cancellationToken: cancellationToken);

      if (dailyPlan is not null)
      {
        vm = await _dailyPlanService.GetForEditAsync(dailyPlan.Id, cancellationToken);
      }
      else
      {
        vm = await _dailyPlanService.GetForEditAsync(0, cancellationToken);
        vm.PlanDate = date.Value;
      }
    }
    else
    {
      vm = await _dailyPlanService.GetForEditAsync(0, cancellationToken);
    }

    // ============================================================
    // SERVER-SIDE DRAFT CHECK (Optional - using Session)
    // ============================================================
    // This is a backup in case localStorage fails
    // You can remove this if you only use localStorage

    var userId = User.GetUserId();
    if (!string.IsNullOrEmpty( userId))
    {
      var draft = _draftService.LoadDraft(userId, id, date);
      if (draft != null && draft.Commitments.Any())
      {
        // Only use server draft if client-side draft doesn't exist
        // The client-side will check localStorage first
        TempData["DraftExists"] = true;
        TempData["DraftDate"] = draft.PlanDate.ToString("yyyy-MM-dd");
        TempData["DraftCount"] = draft.Commitments.Count;

        // Don't override the view model with server draft
        // Let the client decide which draft to use
      }
    }

    ViewBag.CommitmentIndex = vm.Commitments?.Count ?? 0;
    ViewData["CurrentPlanDate"] = vm.PlanDate;

    return View(vm);
  }


  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(
    DailyPlanVm vm,
    CancellationToken cancellationToken = default)
  {
    ViewData["CurrentPlanDate"] = vm.PlanDate;

    if (!ModelState.IsValid)
    {
      await _dailyPlanService.ReloadLookupsAsync(vm, cancellationToken);
      return View(vm);
    }

    await _dailyPlanService.SaveAsync(
        vm,
        User.GetUserFullname()!,
        cancellationToken);

    // Delete draft after successful save
    var userId = User.GetUserId();
    var planId = vm.Id > 0 ? vm.Id : 0;
    _draftService.DeleteDraft(userId, planId, vm.PlanDate);

    TempData["success"] =
        vm.Id == 0
        ? "تم إنشاء الخطة اليومية بنجاح"
        : "تم تعديل الخطة اليومية بنجاح";

    return RedirectToAction(nameof(Details), "DailyPlan", new { date = vm.PlanDate });
  }

  // ============================================================
  // DELETE
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  public async Task<IActionResult> Delete(
      int id,
      CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == id,
        include: q => q
            .Include(x => x.Commitments)
                .ThenInclude(x => x.CommitmentBranches),
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      TempData["error"] = Messages.ItemNotFound;
      return RedirectToAction(nameof(Index));
    }

    try
    {
      foreach (var commitment in plan.Commitments)
      {
        commitment.CommitmentBranches.Clear();
      }

      _unitOfWork.Commitments.RemoveRange(plan.Commitments);
      _unitOfWork.DailyPlans.Remove(plan);

      var result = await _unitOfWork.CompleteAsync(cancellationToken);

      if (result > 0)
      {
        // Delete draft after successful delete
        var userId = User.GetUserId();
        _draftService.DeleteDraft(userId, id, null);

        TempData["success"] = Messages.SuccessRemoveItem;
        TempData["ResetCalendar"] = true;

        return RedirectToAction(nameof(Index));
      }

      TempData["error"] = Messages.ErrorRemoveItem;
      return RedirectToAction(nameof(Index));
    }
    catch
    {
      TempData["error"] = Messages.ErrorRemoveItem;
      return RedirectToAction(nameof(Index));
    }
  }
  // ============================================================
  // TOGGLE HIDE FROM REPORT
  // ============================================================



  [HttpPost]
  public async Task<IActionResult> ToggleHideCommitmentFromReport(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var hidden = await _dailyPlanService.ToggleHideCommitmentFromReport(
        commitmentId,
        cancellationToken);

    return Ok(new
    {
      success = true,
      hidden
    });
  }

  // ============================================================
  // TOGGLE INSIDE FIRST
  // ============================================================

  [HttpPost]
  public async Task<IActionResult> ToggleInsideFirst(
      int planId,
      CancellationToken cancellationToken = default)
  {
    var plan = await _unitOfWork.DailyPlans.GetAsync(
        x => x.Id == planId,
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      return NotFound(new { success = false, message = "الخطة غير موجودة" });
    }

    plan.IsInsideFirst = !plan.IsInsideFirst;
    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      isInsideFirst = plan.IsInsideFirst
    });
  }
  // ============================================================
  // GENERATE MONTHLY PLANS
  // ============================================================


  // ============================================================
  // GET LOOKUP DATA FOR DRAFT RESTORATION
  // ============================================================

  [HttpGet]
  public async Task<IActionResult> GetLookupData(
      string placeIds,
      string branchIds,
      CancellationToken cancellationToken = default)
  {
    var result = new
    {
      success = true,
      places = new Dictionary<int, string>(),
      branches = new Dictionary<int, string>()
    };

    if (!string.IsNullOrEmpty(placeIds))
    {
      var ids = placeIds.Split(',').Select(int.Parse).ToList();
      var places = await _unitOfWork.Places.GetAllAsync(
          x => ids.Contains(x.Id) && !x.IsDeleted,
          cancellationToken: cancellationToken);

      foreach (var place in places)
      {
        result.places[place.Id] = place.Name;
      }
    }

    if (!string.IsNullOrEmpty(branchIds))
    {
      var ids = branchIds.Split(',').Select(int.Parse).ToList();
      var branches = await _unitOfWork.Branches.GetAllAsync(
          x => ids.Contains(x.Id) && x.IsActive,
          cancellationToken: cancellationToken);

      foreach (var branch in branches)
      {
        result.branches[branch.Id] = branch.Name;
      }
    }

    return Ok(result);
  }


  public async Task<IActionResult> GenerateMonthDailyPlans(
      CancellationToken cancellationToken = default)
  {
    int month = DateTime.Now.Month;
    int year = DateTime.Now.Year;

    await _dailyPlanService.GenerateMonthDailyPlans(
        year,
        month,
        User.GetUserFullname()!,
        cancellationToken);

    TempData["success"] = "تم إنشاء خطط الشهر بنجاح";

    return RedirectToAction(nameof(Index));
  }

  // ============================================================
  // ATTENDANCE MANAGEMENT ENDPOINTS
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  public async Task<IActionResult> UpdateAttendance(
      int commitmentId,
      string attendances,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    commitment.Attendances = attendances ?? string.Empty;
    commitment.UpdatedDate = DateTime.UtcNow;
    commitment.UpdatedBy = User.GetUserFullname();

    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      message = "تم تحديث الحضور بنجاح"
    });
  }

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> GetAttendances(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    return Ok(new
    {
      success = true,
      attendances = commitment.Attendances ?? string.Empty
    });
  }

  // ============================================================
  // BRANCH MANAGEMENT ENDPOINTS (Optional)
  // ============================================================

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpPost]
  public async Task<IActionResult> UpdateBranches(
      int commitmentId,
      List<int> branchIds,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        include: q => q
            .Include(x => x.CommitmentBranches),
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    // Clear existing branches
    commitment.CommitmentBranches.Clear();

    // Add new branches
    foreach (var branchId in branchIds ?? [])
    {
      commitment.CommitmentBranches.Add(new CommitmentBranch
      {
        BranchId = branchId
      });
    }

    commitment.UpdatedDate = DateTime.UtcNow;
    commitment.UpdatedBy = User.GetUserFullname();

    await _unitOfWork.CompleteAsync(cancellationToken);

    return Ok(new
    {
      success = true,
      message = "تم تحديث الفروع بنجاح"
    });
  }

  [Authorize(Roles = DefaultRoles.DailyPlanner)]
  [HttpGet]
  public async Task<IActionResult> GetBranches(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        include: q => q
            .Include(x => x.CommitmentBranches)
                .ThenInclude(x => x.Branch),
        cancellationToken: cancellationToken);

    if (commitment is null)
    {
      return NotFound(new
      {
        success = false,
        message = "الالتزام غير موجود"
      });
    }

    return Ok(new
    {
      success = true,
      branchIds = commitment.CommitmentBranches
            .Select(x => x.BranchId)
            .ToList(),
      branchNames = commitment.CommitmentBranches
            .Select(x => x.Branch.Name)
            .ToList()
    });
  }



  List<string> GetAttendancesList(string attendances)
  {
    if (string.IsNullOrWhiteSpace(attendances))
      return new List<string>();

    return attendances.Split(',', StringSplitOptions.RemoveEmptyEntries)
                     .Select(a => a.Trim())
                     .ToList();
  }


  // ============================================================
  // EXPORT WORD
  // ============================================================
  [HttpGet]
  public async Task<IActionResult> ExportWord(
      DailyPlanRequestVM requestVM,
      CancellationToken cancellationToken = default)
  {
    try
    {
      var vm = await _dailyPlanService.GetForPrintAsync(requestVM, cancellationToken);

      using var ms = new MemoryStream();

      using (var word = WordprocessingDocument.Create(
          ms,
          WordprocessingDocumentType.Document))
      {
        var mainPart = word.AddMainDocumentPart();

        mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
        var body = new Body();
        mainPart.Document.Append(body);

        //--------------------------------------------------
        // Government Header with Logo and Agency Name
        //--------------------------------------------------
        body.Append(CreateGovernmentHeader());

        //--------------------------------------------------
        // Main Title
        //--------------------------------------------------
        body.Append(CreateTitle(
            $"الإلتزامات الرئيسية عن يوم {vm.PlanDate:dd/MM/yyyy}"));

        body.Append(new Paragraph());

        //--------------------------------------------------
        // Determine Display Order Based on IsInsideFirst
        //--------------------------------------------------
        if (vm.IsInsideFirst)
        {
          // Inside Commitments FIRST
          body.Append(CreateHeading("الإلتزامات الداخلية"));
          body.Append(CreateCommitmentsTable(vm.InsideCommitments));
          body.Append(new Paragraph());

          // Outside Commitments SECOND
          body.Append(CreateHeading("الإلتزامات الخارجية"));
          body.Append(CreateCommitmentsTable(vm.OutsideCommitments));
          body.Append(new Paragraph());
        }
        else
        {
          // Outside Commitments FIRST
          body.Append(CreateHeading("الإلتزامات الخارجية"));
          body.Append(CreateCommitmentsTable(vm.OutsideCommitments));
          body.Append(new Paragraph());

          // Inside Commitments SECOND
          body.Append(CreateHeading("الإلتزامات الداخلية"));
          body.Append(CreateCommitmentsTable(vm.InsideCommitments));
          body.Append(new Paragraph());
        }

        //--------------------------------------------------
        // Signatures
        //--------------------------------------------------
        body.Append(CreateHeading("التوقيعات"));
        body.Append(CreateSignaturesTable(vm));

        //--------------------------------------------------
        // Page Settings
        //--------------------------------------------------
        body.Append(CreatePageSettings());

        mainPart.Document.Save();
      }

      return File(
          ms.ToArray(),
          "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
          $"DailyPlan-{vm.PlanDate:yyyyMMdd}.docx");
    }
    catch (Exception ex)
    {
      TempData["error"] = "حدث خطأ أثناء تصدير المستند: " + ex.Message;
      return RedirectToAction("Details", new { id = requestVM.Id });
    }
  }

  // ============================================================
  // HELPER METHODS
  // ============================================================

  /// <summary>
  /// Creates the government header with logo and agency name
  /// </summary>
  private Table CreateGovernmentHeader()
  {
    var table = new Table();

    // Table properties
    var tableProperties = new TableProperties(
        new TableWidth()
        {
          Width = "5000",
          Type = TableWidthUnitValues.Pct
        });

    // Add borders to table
    tableProperties.AppendChild(new TableBorders(
        new TopBorder { Val = BorderValues.Single, Size = 4 },
        new BottomBorder { Val = BorderValues.Single, Size = 4 },
        new LeftBorder { Val = BorderValues.Single, Size = 4 },
        new RightBorder { Val = BorderValues.Single, Size = 4 },
        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
        new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }
    ));

    table.AppendChild(tableProperties);

    // Create row with two columns: Logo and Agency Name
    var row = new TableRow();

    // Column 1: Logo (using text symbol for now)
    var logoCell = new TableCell();
    var logoParagraph = CreateParagraph("📋", 32, true, true);
    logoCell.Append(logoParagraph);
    row.Append(logoCell);

    // Column 2: Agency Name
    var titleCell = new TableCell();
    var agencyParagraph = CreateParagraph(
        "جهاز الخدمات العامة للقوات المسلحة",
        28,
        true,
        true);
    titleCell.Append(agencyParagraph);
    row.Append(titleCell);

    table.Append(row);

    return table;
  }

  /// <summary>
  /// Creates the main title paragraph
  /// </summary>
  private Paragraph CreateTitle(string text)
  {
    var paragraph = new Paragraph();

    var properties = new ParagraphProperties(
        new Justification() { Val = JustificationValues.Center },
        new BiDi(),
        new SpacingBetweenLines()
        {
          Before = "400",
          After = "400"
        });

    paragraph.Append(properties);

    var run = new Run();
    run.Append(new RunProperties(
        new Bold(),
        new FontSize() { Val = "40" }, // 20pt
        new RunFonts()
        {
          ComplexScript = "Traditional Arabic",
          Ascii = "Arial",
          HighAnsi = "Arial"
        }));

    run.Append(new Text(text));
    paragraph.Append(run);

    return paragraph;
  }

  /// <summary>
  /// Creates a heading paragraph
  /// </summary>
  private Paragraph CreateHeading(string text)
  {
    var paragraph = new Paragraph();

    var properties = new ParagraphProperties(
        new Justification() { Val = JustificationValues.Center },
        new BiDi(),
        new SpacingBetweenLines()
        {
          Before = "400",
          After = "200"
        });

    paragraph.Append(properties);

    var run = new Run();
    run.Append(new RunProperties(
        new Bold(),
        new FontSize() { Val = "32" }, // 16pt
        new Underline() { Val = UnderlineValues.Single },
        new RunFonts()
        {
          ComplexScript = "Traditional Arabic",
          Ascii = "Arial",
          HighAnsi = "Arial"
        }));

    run.Append(new Text(text));
    paragraph.Append(run);

    return paragraph;
  }

  /// <summary>
  /// Creates a paragraph with custom formatting
  /// </summary>
  private Paragraph CreateParagraph(
      string text,
      int fontSize = 24,
      bool bold = false,
      bool center = false)
  {
    var paragraph = new Paragraph();

    var properties = new ParagraphProperties();
    properties.BiDi = new BiDi();
    properties.Justification = new Justification()
    {
      Val = center ? JustificationValues.Center : JustificationValues.Right
    };

    paragraph.Append(properties);

    var run = new Run();

    var runProperties = new RunProperties();
    runProperties.RunFonts = new RunFonts()
    {
      ComplexScript = "Traditional Arabic",
      Ascii = "Arial",
      HighAnsi = "Arial"
    };
    runProperties.FontSize = new FontSize() { Val = (fontSize * 2).ToString() };

    if (bold)
      runProperties.Bold = new Bold();

    run.Append(runProperties);
    run.Append(new Text(text));

    paragraph.Append(run);

    return paragraph;
  }

  /// <summary>
  /// Creates a table row for commitments
  /// </summary>
  private TableRow CreateRow(
      bool header,
      params string[] values)
  {
    var row = new TableRow();

    foreach (var value in values)
    {
      var cell = new TableCell();

      var cellProperties = new TableCellProperties();

      // Set vertical alignment
      cellProperties.TableCellVerticalAlignment =
          new TableCellVerticalAlignment()
          {
            Val = TableVerticalAlignmentValues.Center
          };

      // Set cell margins
      cellProperties.TableCellMargin = new TableCellMargin()
      {
        LeftMargin = new LeftMargin() { Width = "100", Type = TableWidthUnitValues.Dxa },
        RightMargin = new RightMargin() { Width = "100", Type = TableWidthUnitValues.Dxa }
      };

      if (header)
      {
        cellProperties.Shading = new Shading()
        {
          Fill = "E8E8E8",
          Val = ShadingPatternValues.Clear
        };
      }

      cell.Append(cellProperties);

      var paragraph = CreateParagraph(
          value,
          header ? 22 : 20,
          header,
          true);

      cell.Append(paragraph);
      row.Append(cell);
    }

    return row;
  }

  /// <summary>
  /// Creates the commitments table
  /// </summary>
  private Table CreateCommitmentsTable(
      IEnumerable<CommitmentPrintVm> commitments)
  {
    var table = new Table();

    // Table properties
    var tableProperties = new TableProperties(
        new TableStyle() { Val = "TableGrid" },
        new TableWidth()
        {
          Width = "5000",
          Type = TableWidthUnitValues.Pct
        });

    // Add borders
    tableProperties.AppendChild(new TableBorders(
        new TopBorder { Val = BorderValues.Single, Size = 6 },
        new BottomBorder { Val = BorderValues.Single, Size = 6 },
        new LeftBorder { Val = BorderValues.Single, Size = 6 },
        new RightBorder { Val = BorderValues.Single, Size = 6 },
        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
        new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
    ));

    table.AppendChild(tableProperties);

    // Header row
    table.Append(CreateRow(
        true,
        "م",
        "الوقت",
        "الإلتزام",
        "الحاضرون",
        "المكان",
        "الفرع المختص"));

    // Data rows
    int i = 1;
    foreach (var item in commitments)
    {
      // Handle attendances as comma-separated string
      var attendancesText = string.IsNullOrEmpty(item.Attendances)
          ? "لا يوجد"
          : item.Attendances;

      // Handle branches
      var branchesText = item.Branches != null && item.Branches.Any()
          ? string.Join(" - ", item.Branches)
          : "لا يوجد";

      table.Append(CreateRow(
          false,
          i.ToString(),
          item.Time?.ToString("HH:mm") ?? "",
          item.Name,
          attendancesText,
          item.PlaceName,
          branchesText));

      i++;
    }

    // Empty state
    if (!commitments.Any())
    {
      table.Append(CreateRow(
          false,
          "",
          "",
          "لا توجد بيانات",
          "",
          "",
          ""));
    }

    return table;
  }

  /// <summary>
  /// Creates the signatures table
  /// </summary>
  private Table CreateSignaturesTable(DailyPlanPrintVm vm)
  {
    var table = new Table();

    // Table properties
    var tableProperties = new TableProperties(
        new TableStyle() { Val = "TableGrid" },
        new TableWidth()
        {
          Width = "5000",
          Type = TableWidthUnitValues.Pct
        });

    // Add borders
    tableProperties.AppendChild(new TableBorders(
        new TopBorder { Val = BorderValues.Single, Size = 6 },
        new BottomBorder { Val = BorderValues.Single, Size = 6 },
        new LeftBorder { Val = BorderValues.Single, Size = 6 },
        new RightBorder { Val = BorderValues.Single, Size = 6 },
        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
        new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
    ));

    table.AppendChild(tableProperties);

    // Header row
    table.Append(CreateRow(true, "ضابط عظيم", "ضابط نوبتجي الإدارة العامة"));

    // Name row
    table.Append(CreateRow(false, vm.SeniorOfficerName, vm.DutyOfficerName));

    // Phone row
    table.Append(CreateRow(false, vm.SeniorOfficerPhone ?? "", vm.DutyOfficerPhone ?? ""));

    return table;
  }

  /// <summary>
  /// Creates page settings (margins, page size)
  /// </summary>
  private static SectionProperties CreatePageSettings()
  {
    return new SectionProperties(
        new PageSize()
        {
          Width = 11906,  // A4 width in twips
          Height = 16838, // A4 height in twips
          Orient = PageOrientationValues.Portrait
        },
        new PageMargin()
        {
          Top = 720,
          Bottom = 720,
          Left = 720,
          Right = 720
        });
  }

  /// <summary>
  /// Alternative method using HTML to OpenXML conversion
  /// </summary>
  private byte[] ConvertHtmlToWordDocument(string html)
  {
    using var stream = new MemoryStream();

    using (var wordDocument = WordprocessingDocument.Create(
        stream,
        WordprocessingDocumentType.Document))
    {
      var mainPart = wordDocument.AddMainDocumentPart();

      mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document(
          new Body());

      //========================================================
      // Numbering (required for UL / OL)
      //========================================================

      var numberingPart = mainPart.AddNewPart<NumberingDefinitionsPart>();

      numberingPart.Numbering = new Numbering(
          new AbstractNum(
              new Level(
                  new NumberingFormat() { Val = NumberFormatValues.Bullet },
                  new LevelText() { Val = "•" })
              {
                LevelIndex = 0
              })
          {
            AbstractNumberId = 1
          },
          new NumberingInstance(
              new AbstractNumId() { Val = 1 })
          {
            NumberID = 1
          });

      //========================================================
      // HTML -> OpenXML
      //========================================================

      var converter = new HtmlConverter(mainPart);

      converter.Parse(html);

      //========================================================
      // Page setup
      //========================================================

      var body = mainPart.Document.Body;

      body.Append(
          new SectionProperties(
              new PageSize()
              {
                Width = 11906,
                Height = 16838,
                Orient = PageOrientationValues.Portrait
              },
              new PageMargin()
              {
                Top = 720,
                Bottom = 720,
                Left = 720,
                Right = 720
              }
          )
      );

      mainPart.Document.Save();
    }

    return stream.ToArray();
  }




  //[HttpGet]
  //public async Task<IActionResult> ExportWord(
  //  DailyPlanRequestVM requestVM,
  //  CancellationToken cancellationToken = default)
  //{
  //  var vm = await _dailyPlanService.GetForPrintAsync(
  //      requestVM,
  //      cancellationToken);

  //  using var ms = new MemoryStream();

  //  using (var word =
  //      WordprocessingDocument.Create(
  //          ms,
  //          WordprocessingDocumentType.Document))
  //  {
  //    var mainPart = word.AddMainDocumentPart();

  //    mainPart.Document =
  //        new DocumentFormat.OpenXml.Wordprocessing.Document();

  //    var body = new Body();

  //    mainPart.Document.Append(body);

  //    //--------------------------------------------------
  //    // Title
  //    //--------------------------------------------------

  //    body.Append(CreateTitle(
  //        $"الإلتزامات الرئيسية عن يوم {vm.PlanDate:dd/MM/yyyy}"));

  //    //--------------------------------------------------
  //    // Outside Commitments
  //    //--------------------------------------------------

  //    body.Append(CreateHeading("الإلتزامات الخارجية"));

  //    body.Append(
  //        CreateCommitmentsTable(vm.OutsideCommitments));

  //    //--------------------------------------------------
  //    // Inside Commitments
  //    //--------------------------------------------------

  //    body.Append(CreateHeading("الإلتزامات الداخلية"));

  //    body.Append(
  //        CreateCommitmentsTable(vm.InsideCommitments));

  //    //--------------------------------------------------
  //    // Signatures
  //    //--------------------------------------------------

  //    body.Append(CreateHeading("التوقيعات"));

  //    body.Append(CreateSignaturesTable(vm));

  //    mainPart.Document.Save();
  //  }

  //  return File(
  //      ms.ToArray(),
  //      "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
  //      $"DailyPlan-{vm.PlanDate:yyyyMMdd}.docx");
  //}

  //private byte[] GenerateWordDocument(DailyPlanPrintVm vm)
  //{
  //  using var stream = new MemoryStream();

  //  using (var document =
  //      WordprocessingDocument.Create(
  //          stream,
  //          WordprocessingDocumentType.Document))
  //  {
  //    var main = document.AddMainDocumentPart();

  //    main.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
  //    main.Document.Body = new Body();

  //    var body = main.Document.Body;

  //    //------------------------------------------------
  //    // Title
  //    //------------------------------------------------

  //    body.Append(CreateHeading(
  //        $"الإلتزامات الرئيسية عن يوم {vm.PlanDate:dd/MM/yyyy}"));

  //    body.Append(new Paragraph());

  //    //------------------------------------------------
  //    // Inside
  //    //------------------------------------------------

  //    body.Append(CreateHeading("الإلتزامات الداخلية"));

  //    body.Append(CreateCommitmentsTable(vm.InsideCommitments));

  //    body.Append(new Paragraph());

  //    //------------------------------------------------
  //    // Outside
  //    //------------------------------------------------

  //    body.Append(CreateHeading("الإلتزامات الخارجية"));

  //    body.Append(CreateCommitmentsTable(vm.OutsideCommitments));

  //    body.Append(new Paragraph());

  //    //------------------------------------------------
  //    // Signatures
  //    //------------------------------------------------

  //    body.Append(CreateHeading("التوقيعات"));

  //    body.Append(new Paragraph(
  //        new Run(
  //            new Text(
  //                $"ضابط عظيم : {vm.SeniorOfficerName}")
  //        )));

  //    body.Append(new Paragraph(
  //        new Run(
  //            new Text(
  //                $"ضابط نوبتجي : {vm.DutyOfficerName}")
  //        )));

  //    body.Append(CreatePageSettings());
  //    main.Document.Save();
  //  }

  //  return stream.ToArray();
  //}

  //private Table CreateCommitmentsTable(
  //  IEnumerable<CommitmentPrintVm> commitments)
  //{
  //  var table = new Table();
  //  table.AppendChild(

  //  new TableProperties(

  //      new TableStyle()
  //      {
  //        Val = "TableGrid"
  //      },

  //      new TableWidth()
  //      {
  //        Width = "5000",
  //        Type = TableWidthUnitValues.Pct
  //      },

  //      new TableBorders(

  //          new TopBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new BottomBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new LeftBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new RightBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new InsideHorizontalBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new InsideVerticalBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          }
  //      )));
  //  table.AppendChild(new TableProperties(

  //      new TableBorders(

  //          new TopBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new BottomBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new LeftBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new RightBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new InsideHorizontalBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          },

  //          new InsideVerticalBorder
  //          {
  //            Val = BorderValues.Single,
  //            Size = 8
  //          }
  //      )));

  //  //-------------------------------------------------
  //  // Header
  //  //-------------------------------------------------

  //  table.Append(

  //      CreateRow(
  //          true,
  //          "م",
  //          "الوقت",
  //          "الالتزام",
  //          "الحاضرون",
  //          "المكان",
  //          "الفرع"));

  //  //-------------------------------------------------
  //  // Rows
  //  //-------------------------------------------------

  //  int i = 1;

  //  foreach (var item in commitments)
  //  {
  //    table.Append(

  //        CreateRow(

  //            false,

  //            i.ToString(),

  //            item.Time?.ToString("HH:mm") ?? "",

  //            item.Name,

  //            item.Attendances,

  //            item.PlaceName,

  //            string.Join(" - ", item.Branches)));

  //    i++;
  //  }

  //  if (!commitments.Any())
  //  {
  //    table.Append(
  //        CreateRow(
  //            false,
  //            "",
  //            "",
  //            "لا توجد بيانات",
  //            "",
  //            "",
  //            ""));
  //  }

  //  return table;
  //}

  //private Paragraph CreateHeading(string text)
  //{
  //  Paragraph p = CreateParagraph(
  //      text,
  //      28,
  //      true,
  //      true);

  //  var properties =
  //      p.GetFirstChild<ParagraphProperties>();

  //  properties.Append(

  //      new SpacingBetweenLines()
  //      {
  //        Before = "250",
  //        After = "250"
  //      });

  //  return p;
  //}
  //private Paragraph CreateParagraph(
  //  string text,
  //  int fontSize = 24,
  //  bool bold = false,
  //  bool center = false)
  //{
  //  Paragraph paragraph = new();

  //  ParagraphProperties properties = new();

  //  properties.BiDi = new BiDi();

  //  properties.Justification =
  //      new Justification()
  //      {
  //        Val = center
  //              ? JustificationValues.Center
  //              : JustificationValues.Right
  //      };

  //  paragraph.Append(properties);

  //  Run run = new();

  //  RunProperties rp = new();

  //  rp.RunFonts = new RunFonts()
  //  {
  //    ComplexScript = "Traditional Arabic",
  //    Ascii = "Arial",
  //    HighAnsi = "Arial"
  //  };

  //  rp.FontSize = new FontSize()
  //  {
  //    Val = (fontSize * 2).ToString()
  //  };

  //  if (bold)
  //    rp.Bold = new Bold();

  //  run.Append(rp);

  //  run.Append(new Text(text));

  //  paragraph.Append(run);

  //  return paragraph;
  //}

  //private TableRow CreateRow(
  //  bool header,
  //  params string[] values)
  //{
  //  TableRow row = new();

  //  foreach (var value in values)
  //  {
  //    TableCell cell = new();

  //    TableCellProperties cellProperties = new();

  //    cellProperties.TableCellVerticalAlignment =
  //        new TableCellVerticalAlignment()
  //        {
  //          Val = TableVerticalAlignmentValues.Center
  //        };

  //    if (header)
  //    {
  //      cellProperties.Shading =
  //          new Shading()
  //          {
  //            Fill = "D9D9D9",
  //            Val = ShadingPatternValues.Clear
  //          };
  //    }

  //    cell.Append(cellProperties);

  //    cell.Append(
  //        CreateParagraph(
  //            value,
  //            22,
  //            header,
  //            true));

  //    row.Append(cell);
  //  }

  //  return row;
  //}


  //private static SectionProperties CreatePageSettings()
  //{
  //  return new SectionProperties(

  //      new PageSize()
  //      {
  //        Width = 11906,
  //        Height = 16838
  //      },

  //      new PageMargin()
  //      {
  //        Top = 600,
  //        Bottom = 600,
  //        Left = 500,
  //        Right = 500
  //      });
  //}

  //private Table CreateGovernmentHeader()
  //{
  //  Table table = new();

  //  table.AppendChild(

  //      new TableProperties(

  //          new TableWidth()
  //          {
  //            Width = "5000",
  //            Type = TableWidthUnitValues.Pct
  //          }));

  //  TableRow row = new();

  //  //------------------------------------------------
  //  // Logo
  //  //------------------------------------------------

  //  TableCell logoCell = new();

  //  logoCell.Append(

  //      CreateParagraph(
  //          "🛡",
  //          28,
  //          true,
  //          true));

  //  //------------------------------------------------
  //  // Title
  //  //------------------------------------------------

  //  TableCell titleCell = new();

  //  titleCell.Append(

  //      CreateParagraph(
  //          "جهاز الخدمات العامة للقوات المسلحة",
  //          30,
  //          true,
  //          true));

  //  row.Append(titleCell);
  //  row.Append(logoCell);

  //  table.Append(row);

  //  return table;
  //}

  //private Table CreateSignaturesTable(
  //  DailyPlanPrintVm vm)
  //{
  //  Table table = new();

  //  table.AppendChild(

  //      new TableProperties(

  //          new TableStyle()
  //          {
  //            Val = "TableGrid"
  //          },

  //          new TableWidth()
  //          {
  //            Width = "5000",
  //            Type = TableWidthUnitValues.Pct
  //          }));

  //  table.Append(

  //      CreateRow(

  //          true,

  //          "ضابط عظيم",

  //          "ضابط نوبتجي"));

  //  table.Append(

  //      CreateRow(

  //          false,

  //          vm.SeniorOfficerName,

  //          vm.DutyOfficerName));

  //  table.Append(

  //      CreateRow(

  //          false,

  //          vm.SeniorOfficerPhone,

  //          vm.DutyOfficerPhone));

  //  return table;
  //}

  //private byte[] ConvertHtmlToWordDocument(string html)
  //{
  //  using var stream = new MemoryStream();

  //  using (var wordDocument = WordprocessingDocument.Create(
  //      stream,
  //      WordprocessingDocumentType.Document))
  //  {
  //    var mainPart = wordDocument.AddMainDocumentPart();

  //    mainPart.Document =
  //        new DocumentFormat.OpenXml.Wordprocessing.Document(
  //            new Body());

  //    //========================================================
  //    // Numbering (required for UL / OL)
  //    //========================================================

  //    var numberingPart =
  //        mainPart.AddNewPart<NumberingDefinitionsPart>();

  //    numberingPart.Numbering =
  //        new Numbering(
  //            new AbstractNum(
  //                new Level(
  //                    new NumberingFormat()
  //                    {
  //                      Val = NumberFormatValues.Bullet
  //                    },
  //                    new LevelText()
  //                    {
  //                      Val = "•"
  //                    })
  //                {
  //                  LevelIndex = 0
  //                })
  //            {
  //              AbstractNumberId = 1
  //            },

  //            new NumberingInstance(
  //                new AbstractNumId()
  //                {
  //                  Val = 1
  //                })
  //            {
  //              NumberID = 1
  //            });

  //    //========================================================
  //    // HTML -> OpenXML
  //    //========================================================

  //    var converter = new HtmlConverter(mainPart);

  //    converter.Parse(html);

  //    //========================================================
  //    // Page setup
  //    //========================================================

  //    var body = mainPart.Document.Body;

  //    body.Append(

  //        new SectionProperties(

  //            new PageSize()
  //            {
  //              Width = 11906,
  //              Height = 16838
  //            },

  //            new PageMargin()
  //            {
  //              Top = 700,
  //              Bottom = 700,
  //              Left = 700,
  //              Right = 700
  //            }

  //        )

  //    );

  //    mainPart.Document.Save();
  //  }

  //  return stream.ToArray();
  //}
  //private Paragraph CreateTitle(string text)
  //{
  //  var paragraph = new Paragraph();

  //  var properties = new ParagraphProperties(
  //      new Justification()
  //      {
  //        Val = JustificationValues.Center
  //      },
  //      new BiDi(),
  //      new SpacingBetweenLines()
  //      {
  //        Before = "400",
  //        After = "400"
  //      });

  //  paragraph.Append(properties);

  //  var run = new Run();

  //  run.Append(new RunProperties(
  //      new Bold(),
  //      new FontSize() { Val = "36" },          // 18pt
  //      new RunFonts()
  //      {
  //        ComplexScript = "Traditional Arabic",
  //        Ascii = "Arial",
  //        HighAnsi = "Arial"
  //      }));

  //  run.Append(new Text(text));

  //  paragraph.Append(run);

  //  return paragraph;
  //}
}