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
        return date.Month switch
        {
            >= 1 and <= 3 => Anilist.MediaSeason.Winter,
            >= 4 and <= 5 => Anilist.MediaSeason.Spring,
            >= 7 and <= 9 => Anilist.MediaSeason.Summer,
            _ => Anilist.MediaSeason.Fall,
        };
    }
}