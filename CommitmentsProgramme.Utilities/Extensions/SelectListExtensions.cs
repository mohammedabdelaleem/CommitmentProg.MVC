using CommitmentsProgramme.Domain.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CommitmentsProgramme.Utilities.Extensions;

public static class SelectListExtensions
{
  public static IEnumerable<SelectListItem> ToSelectList(
      this IEnumerable<SimpleEntity> source)
  {
    return source.Select(x => new SelectListItem
    {
      Value = x.Id.ToString(),
      Text = x.Name
    });
  }
}