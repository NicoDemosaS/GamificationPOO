using System;
using Gamification.Domain.Model;

namespace Gamification.Domain.Ports
{
    public interface IAwardsWriteStore
    {
        // Must persist badge + xp + log atomically. May throw to simulate failure.
        void SaveConcessionAtomically(Guid studentId, Guid themeId, Guid missionId, string badgeSlug, XpAmount xp, RewardLog log, Guid? requestId = null);
    }
}
