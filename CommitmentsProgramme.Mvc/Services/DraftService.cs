using Newtonsoft.Json;

namespace CommitmentsProgramme.Mvc.Services;

public class DraftService(IHttpContextAccessor httpContextAccessor) : IDraftService
{
  private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

  private string GetUserDraftPrefix(string userId)
  {
    return $"dailyplan-draft-{userId}-";
  }

  public string GetDraftKey(string userId, int? planId, DateOnly? planDate)
  {
    if (planId.HasValue && planId.Value > 0)
    {
      return $"{GetUserDraftPrefix(userId)}{planId.Value}";
    }
    else if (planDate.HasValue)
    {
      return $"{GetUserDraftPrefix(userId)}{planDate.Value:yyyy-MM-dd}";
    }
    return null;
  }

  public DailyPlanVm? LoadDraft(string userId, int? planId, DateOnly? planDate)
  {
    var key = GetDraftKey(userId, planId, planDate);
    if (string.IsNullOrEmpty(key)) return null;

    var context = _httpContextAccessor.HttpContext;
    if (context == null) return null;

    var draftJson = context.Session.GetString(key);
    if (string.IsNullOrEmpty(draftJson)) return null;

    try
    {
      var draft = JsonConvert.DeserializeObject<DraftData>(draftJson);
      return draft?.Data;
    }
    catch
    {
      return null;
    }
  }

  public void SaveDraft(string userId, int? planId, DateOnly? planDate, DailyPlanVm data)
  {
    var key = GetDraftKey(userId, planId, planDate);
    if (string.IsNullOrEmpty(key)) return;

    var context = _httpContextAccessor.HttpContext;
    if (context == null) return;

    var draft = new DraftData
    {
      PlanId = planId ?? 0,
      PlanDate = planDate ?? DateOnly.FromDateTime(DateTime.Today),
      Data = data,
      Timestamp = DateTime.Now
    };

    var draftJson = JsonConvert.SerializeObject(draft);
    context.Session.SetString(key, draftJson);
  }

  public void DeleteDraft(string userId, int? planId, DateOnly? planDate)
  {
    var key = GetDraftKey(userId, planId, planDate);
    if (string.IsNullOrEmpty(key)) return;

    var context = _httpContextAccessor.HttpContext;
    if (context == null) return;

    context.Session.Remove(key);
  }

  public bool DraftExists(string userId, int? planId, DateOnly? planDate)
  {
    var key = GetDraftKey(userId, planId, planDate);
    if (string.IsNullOrEmpty(key)) return false;

    var context = _httpContextAccessor.HttpContext;
    if (context == null) return false;

    return !string.IsNullOrEmpty(context.Session.GetString(key));
  }

  public List<DraftInfo> GetAllDrafts(string userId)
  {
    var drafts = new List<DraftInfo>();
    var context = _httpContextAccessor.HttpContext;
    if (context == null) return drafts;

    var prefix = GetUserDraftPrefix(userId);
    var keys = context.Session.Keys.Where(k => k.StartsWith(prefix));

    foreach (var key in keys)
    {
      try
      {
        var draftJson = context.Session.GetString(key);
        if (!string.IsNullOrEmpty(draftJson))
        {
          var draft = JsonConvert.DeserializeObject<DraftData>(draftJson);
          if (draft != null)
          {
            drafts.Add(new DraftInfo
            {
              PlanId = draft.PlanId > 0 ? draft.PlanId : null,
              PlanDate = draft.PlanDate,
              Timestamp = draft.Timestamp,
              CommitmentCount = draft.Data?.Commitments?.Count ?? 0
            });
          }
        }
      }
      catch
      {
        // Skip invalid drafts
      }
    }

    return drafts.OrderByDescending(d => d.Timestamp).ToList();
  }

  private class DraftData
  {
    public int PlanId { get; set; }
    public DateOnly PlanDate { get; set; }
    public DailyPlanVm Data { get; set; }
    public DateTime Timestamp { get; set; }
  }
}