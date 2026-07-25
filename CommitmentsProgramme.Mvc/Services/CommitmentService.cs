namespace CommitmentsProgramme.Mvc.Services;

public class CommitmentService(IUnitOfWork unitOfWork) : ICommitmentService
{
  private readonly IUnitOfWork _unitOfWork = unitOfWork;

  public async Task GenerateCommitments(
      int dailyPlanId,
      string username,
      CancellationToken cancellationToken = default)
  {
    var rnd = Random.Shared;

    var plan = await _unitOfWork.DailyPlans.GetAsync(
        p => p.Id == dailyPlanId,
        cancellationToken: cancellationToken);

    if (plan is null)
    {
      throw new InvalidOperationException($"DailyPlan with Id {dailyPlanId} was not found.");
    }

    var types = (await _unitOfWork.CommitmentTypes.GetAllAsync(cancellationToken: cancellationToken)).ToList();
    var places = (await _unitOfWork.Places.GetAllAsync(cancellationToken: cancellationToken)).ToList();
    var branches = (await _unitOfWork.Branches.GetAllAsync(cancellationToken: cancellationToken))
        .Select(x => x.Id)
        .ToList();

    // Sample attendance text for generation
    string[] attendanceSamples =
    {
            "الرائد أحمد محمد\nالنقيب خالد عبدالله\nالملازم أول سعيد راشد",
            "العقيد سيف القبيسي\nالمقدم راشد المنصوري\nالرائد خليفة الكعبي",
            "النقيب طارق الحمادي\nالملازم أول مبارك الظاهري\nالرقيب سالم النيادي",
            "المقدم حمدان بن سهيل\nالرائد محمد المهيري\nالنقيب عبدالله البلوشي",
            "العميد راشد المكتوم\nالعقيد محمد الكتبي\nالمقدم سعيد الطنيجي",
            "الرائد خميس البلوشي\nالنقيب عيسى الحمادي\nالملازم أول راشد الشحي",
            "العقيد عبدالعزيز النعيمي\nالمقدم خالد العبيدلي\nالرائد علي الكندي",
            "النقيب سيف الحصاني\nالملازم أول محمد المنصوري\nالرقيب أحمد السويدي",
            "المقدم طحنون بن زايد\nالرائد محمد العامري\nالنقيب خليفة المهيري",
            "العميد محمد الغفلي\nالعقيد سعيد النيادي\nالمقدم راشد الحمادي",
            "الرائد سالم الكعبي\nالنقيب خميس المنصوري\nالملازم أول أحمد البلوشي",
            "العقيد عبدالله القمزي\nالمقدم محمد الكعبي\nالرائد سيف المري"
        };

    string[] titles =
    {
           "تأمين بوابة الوحدة الرئيسية ومتابعة حركة الدخول والخروج طوال فترة الخدمة",
"عقد اجتماع القيادة لمراجعة المهام اليومية ومناقشة المستجدات التشغيلية",
"تنفيذ مرور ميداني على جميع المواقع للتأكد من جاهزية القوة المكلفة",
"إجراء تفتيش دوري على جميع المرافق للتأكد من الالتزام بالتعليمات",
"استقبال اللجنة الرسمية ومرافقتها أثناء تنفيذ أعمال التفتيش والمتابعة",
"تأمين مخزن السلاح والتأكد من سلامة إجراءات الحفظ والتخزين",
"مراجعة القوة والتأكد من اكتمال الأفراد وجاهزيتهم لتنفيذ المهام",
"متابعة أعمال النظافة داخل الوحدة والتأكد من الالتزام بالمعايير المطلوبة",
"تنفيذ التدريب الصباحي لجميع الأفراد وفق الخطة التدريبية اليومية المعتمدة",
"تنفيذ زيارة ميدانية لمتابعة سير العمل والتأكد من انتظام الأداء",
"استلام العهدة ومراجعة جميع الأصناف والتأكد من مطابقتها للسجلات",
"مراجعة المركبات العسكرية والتأكد من جاهزيتها الفنية للتشغيل الفوري",
"تفقد الموقع بالكامل للتأكد من سلامة الإجراءات الأمنية والتنظيمية",
"تنفيذ جولة تفقدية على جميع النقاط لمتابعة مستوى الانضباط العام",
"متابعة مستوى الانضباط العسكري والتأكد من الالتزام بجميع التعليمات",
"تأمين المحيط الخارجي للوحدة ومراقبة جميع التحركات غير المعتادة",
"تنفيذ إجراءات تبديل النوبة وفق التعليمات المنظمة وسجل الاستلام والتسليم",
"استلام النوبة والتأكد من استلام جميع المهام والعهد بشكل كامل",
"تسليم النوبة بعد الانتهاء من جميع المهام وتوثيق الملاحظات اللازمة",
"مراجعة جميع التجهيزات والتأكد من جاهزيتها للاستخدام عند الحاجة",
"فحص المعدات المستخدمة والتأكد من سلامتها وصلاحيتها للعمل بكفاءة",
"اختبار أجهزة الاتصال والتأكد من كفاءة التشغيل وجودة الإرسال والاستقبال",
"متابعة أعمال الصيانة الدورية والتأكد من تنفيذها وفق الخطة المحددة",
"توزيع المهام على الأفراد وفق خطة العمل اليومية والتعليمات الصادرة",
"حصر جميع العهد ومراجعتها والتأكد من مطابقة البيانات مع السجلات",
"تنظيم الطابور الصباحي والتأكد من اكتمال القوة والالتزام بالتعليمات",
"متابعة أفراد الحراسة والتأكد من تنفيذ المهام بالمستوى المطلوب",
"تنفيذ إجراءات إخلاء الموقع وفق الخطة المعتمدة والتعليمات الأمنية",
"تنفيذ جميع التعليمات الصادرة من القيادة ومتابعة مدى الالتزام بها",
"رصد جميع الملاحظات التشغيلية ورفعها ضمن التقرير اليومي للقيادة",
"متابعة مستوى الجاهزية العامة لجميع الأفراد والمعدات داخل الوحدة",
"تأمين المدخل الرئيسي للوحدة وتنظيم حركة الدخول والخروج بشكل آمن",
"تفتيش الأسوار الخارجية والتأكد من سلامتها وعدم وجود أي ملاحظات",
"مراجعة خطة التأمين والتأكد من جاهزيتها للتعامل مع جميع المواقف",
"متابعة نقاط الحراسة والتأكد من التزام جميع الأفراد بالمهام المكلفين بها",
"فحص أنظمة الإنذار والتأكد من كفاءتها وجاهزيتها للعمل المستمر",
"عقد اجتماع الضباط لمناقشة خطة العمل ومراجعة التكليفات اليومية",
"عقد اجتماع الصف لمراجعة التعليمات ومتابعة تنفيذ المهام المطلوبة",
"توزيع الذخيرة على الأفراد وفق التعليمات والسجلات الرسمية المعتمدة",
"استلام الذخيرة ومراجعة الكميات والتأكد من مطابقتها للسجلات الرسمية",
"إجراء جرد شامل للمخازن والتأكد من مطابقة الموجودات مع القيود",
"مراجعة السجلات اليومية والتأكد من صحة البيانات المدونة بها",
"تحديث البيانات الإدارية والتشغيلية وفق آخر المستجدات والتعليمات",
"تأمين ساحة الانتظار وتنظيم حركة المركبات والأفراد داخلها",
"تجهيز قوة التحرك والتأكد من جاهزية الأفراد والمعدات قبل التنفيذ",
"استقبال الزوار وإنهاء جميع إجراءات الدخول وفق التعليمات الأمنية",
"متابعة كاميرات المراقبة والتأكد من تغطية جميع المواقع الحيوية",
"فحص البوابات الرئيسية والفرعية والتأكد من سلامة التشغيل المستمر",
"تقييم أداء الأفراد أثناء تنفيذ المهام ورفع التوصيات اللازمة",
"إعداد التقرير اليومي متضمناً جميع الأعمال المنفذة والملاحظات والتوصيات",
"متابعة تنفيذ خطة الطوارئ والتأكد من جاهزية جميع الفرق المكلفة",
"إجراء مراجعة شاملة لمخارج الطوارئ والتأكد من صلاحيتها للاستخدام",
"التأكد من جاهزية مولدات الكهرباء الاحتياطية وإجراء التشغيل التجريبي",
"تنفيذ جولة ليلية لمتابعة الحالة الأمنية داخل جميع المواقع الحيوية",
"مراجعة توزيع أفراد الخدمة والتأكد من تغطية جميع نقاط التأمين",
"متابعة أعمال الإصلاحات الجارية والتأكد من الالتزام بالخطة الزمنية",
"استلام تقرير الحالة الأمنية ومراجعته قبل رفعه إلى القيادة المختصة",
"تنفيذ تدريب عملي على إجراءات الإخلاء السريع لجميع أفراد القوة",
"التأكد من سلامة معدات مكافحة الحريق وجاهزيتها للاستخدام الفوري",
"مراجعة خطة انتشار القوة بما يتناسب مع الموقف الأمني الحالي",
"إجراء فحص دوري لشبكات الإضاءة الخارجية والتأكد من كفاءة تشغيلها",
"متابعة تنفيذ أوامر القيادة والتأكد من الالتزام بجميع التعليمات الصادرة",
"استقبال فريق الصيانة وتسهيل تنفيذ الأعمال داخل المواقع المحددة",
"مراجعة كشوف الحضور والانصراف والتأكد من صحة جميع البيانات المسجلة",
"إجراء تفتيش مفاجئ على نقاط الخدمة لقياس مستوى الانضباط والجاهزية",
"متابعة إجراءات استلام وتسليم المعدات بين أفراد النوبات المختلفة",
"إعداد بيان بالملاحظات التشغيلية ورفعه إلى المسؤول المختص للمراجعة",
"تنفيذ مراجعة شاملة لخطة العمل اليومية وتحديثها عند الحاجة الفعلية",
"متابعة جاهزية وسائل النقل والتأكد من صلاحيتها لتنفيذ جميع المهام",
"التأكد من تطبيق جميع إجراءات السلامة المهنية داخل مواقع العمل المختلفة"
        };

    int count = rnd.Next(4, 9);

    for (int i = 0; i < count; i++)
    {
      // Select random branches (1-3 branches)
      int branchCount = rnd.Next(1, 4);
      var selectedBranches = branches
          .OrderBy(x => rnd.Next())
          .Take(branchCount)
          .ToList();

      var commitment = new Commitment
      {
        Name = titles[rnd.Next(titles.Length)],
        Time = new TimeOnly(
              rnd.Next(7, 18),
              rnd.Next(0, 60)),
        CommitmentBranches = selectedBranches
              .Select(branchId => new CommitmentBranch
              {
                BranchId = branchId
              })
              .ToList(),
        DailyPlanId = dailyPlanId,
        Priority = rnd.Next(1, 5),
        CommitmentTypeId = types[rnd.Next(types.Count)].Id,
        PlaceId = places[rnd.Next(places.Count)].Id,
        Status = CommitmentStatus.InProgress,
        // Generate random attendance text
        Attendances = attendanceSamples[rnd.Next(attendanceSamples.Length)],
        IsHiddenFromReport = false
      };

      await _unitOfWork.Commitments.SaveAsync(
          commitment,
          username,
          cancellationToken);
    }

    await _unitOfWork.CompleteAsync(cancellationToken);
  }

  public async Task<bool> AddAttendanceToCommitment(
      int commitmentId,
      string attendanceText,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
      return false;

    // Append new attendance text with newline separator
    if (!string.IsNullOrEmpty(commitment.Attendances))
    {
      commitment.Attendances += "\n" + attendanceText;
    }
    else
    {
      commitment.Attendances = attendanceText;
    }

    await _unitOfWork.CompleteAsync(cancellationToken);
    return true;
  }

  public async Task<bool> UpdateAttendanceText(
      int commitmentId,
      string attendanceText,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    if (commitment is null)
      return false;

    commitment.Attendances = attendanceText ?? string.Empty;

    await _unitOfWork.CompleteAsync(cancellationToken);
    return true;
  }

  public async Task<string> GetAttendanceText(
      int commitmentId,
      CancellationToken cancellationToken = default)
  {
    var commitment = await _unitOfWork.Commitments.GetAsync(
        x => x.Id == commitmentId,
        cancellationToken: cancellationToken);

    return commitment?.Attendances ?? string.Empty;
  }
}