namespace CommitmentsProgramme.Mvc.Services;

public interface IDraftService
{
  string GetDraftKey(string userId, int? planId, DateOnly? planDate);
  DailyPlanVm? LoadDraft(string userId, int? planId, DateOnly? planDate);
  void SaveDraft(string userId, int? planId, DateOnly? planDate, DailyPlanVm data);
  void DeleteDraft(string userId, int? planId, DateOnly? planDate);
  bool DraftExists(string userId, int? planId, DateOnly? planDate);
  List<DraftInfo> GetAllDrafts(string userId);
}
