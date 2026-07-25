namespace CommitmentsProgramme.Utilities.Extensions;

public static class Shuffle
{
  public static List<T> ShuffleList<T>(IEnumerable<T> source)
  {
    return source
        .OrderBy(_ => Guid.NewGuid())
        .ToList();
  }
} 