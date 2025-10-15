using System;
using Gamification.Domain.Model;

namespace Gamification.Domain.Ports
{
    public record ThemeBonusInfo(DateTimeOffset? BonusStartDate, DateTimeOffset? BonusFullWeightEndDate, DateTimeOffset? BonusFinalDate, int XpBase, int XpFullWeight, int XpReducedWeight);

    public interface IAwardsReadStore
    {
        bool MissaoConcluida(Guid studentId, Guid missionId);
        bool HasConcessionByNaturalKey(Guid studentId, Guid themeId, Guid missionId, string badgeSlug);
        ThemeBonusInfo? GetThemeBonusInfo(Guid themeId);
        // idempotency by request id
        bool HasRequestId(Guid requestId);
    }
}
