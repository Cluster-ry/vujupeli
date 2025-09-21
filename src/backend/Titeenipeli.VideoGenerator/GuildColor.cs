using SixLabors.ImageSharp;
using Titeenipeli.Common.Enums;

namespace Titeenipeli.VideoGenerator;

public static class GuildColor
{
    public static Color GetGuildColor(GuildName guild)
    {
        return guild switch
        {
            GuildName.Nobody => Color.FromRgba(0, 0, 0, 0),
            GuildName.Fux => Color.FromRgba(255, 98, 0, 127),
            GuildName.Trainee => Color.FromRgba(191, 255, 0, 127),
            GuildName.Junior => Color.FromRgba(255, 0, 0, 127),
            GuildName.Mid => Color.FromRgba(111, 255, 0, 127),
            GuildName.Senior => Color.FromRgba(0, 255, 149, 127),
            GuildName.Overtime => Color.FromRgba(0, 255, 247, 127),
            GuildName.Retirement => Color.FromRgba(0, 0, 255, 127),
            _ => throw new ArgumentOutOfRangeException(nameof(guild), guild, null)
        };
    }
}