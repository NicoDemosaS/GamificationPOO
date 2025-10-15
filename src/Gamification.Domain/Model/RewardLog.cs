using System;

namespace Gamification.Domain.Model
{
    public sealed record RewardLog(Guid StudentId, Guid ThemeId, Guid MissionId, string BadgeSlug, XpAmount Xp, string Source, string Reason, DateTimeOffset When);
}
