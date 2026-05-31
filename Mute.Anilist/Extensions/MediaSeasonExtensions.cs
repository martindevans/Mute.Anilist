namespace Mute.Anilist.Extensions;

public static class MediaSeasonExtensions
{
    /// <summary>
    /// Get the media season this date is in
    /// </summary>
    /// <returns></returns>
    public static MediaSeason MediaSeason(this DateTime date)
    {
        return new DateOnly(date.Year, date.Month, date.Day).MediaSeason();
    }
    
    /// <summary>
    /// Get the media season this date is in
    /// </summary>
    /// <returns></returns>
    public static MediaSeason MediaSeason(this DateOnly date)
    {
        var month = DateTime.Now.Month;

        return month switch
        {
            >= 0 and <= 2 => Anilist.MediaSeason.Winter,
            >= 3 and <= 5 => Anilist.MediaSeason.Spring,
            >= 6 and <= 8 => Anilist.MediaSeason.Summer,
            _ => Anilist.MediaSeason.Fall,
        };
    }
}