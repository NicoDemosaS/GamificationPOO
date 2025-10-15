using System;
using Gamification.Domain.Model;
using Gamification.Domain.Ports;
using Gamification.Domain.Policies;

namespace Gamification.Domain.Awards
{
    public sealed class AwardResult
    {
        public bool Granted { get; init; }
        public XpAmount Xp { get; init; } = XpAmount.Zero;
        public string Justification { get; init; } = string.Empty;
        public bool AlreadyExisted { get; init; } = false;
    }

    public sealed class AwardBadgeService
    {
        private readonly IAwardsReadStore _read;
        private readonly IAwardsWriteStore _write;

        public AwardBadgeService(IAwardsReadStore readStore, IAwardsWriteStore writeStore)
        {
            _read = readStore;
            _write = writeStore;
        }

        public AwardResult AwardBadge(Guid studentId, Guid themeId, Guid missionId, string badgeSlug, DateTimeOffset now, Guid? requestId = null)
        {
            // Idempotency by requestId
            if (requestId != null && _read.HasRequestId(requestId.Value))
            {
                // If request already seen, treat as idempotent success without duplicating
                return new AwardResult { Granted = true, AlreadyExisted = true, Xp = XpAmount.Zero, Justification = "request_id_replayed" };
            }

            // Eligibility
            if (!_read.MissaoConcluida(studentId, missionId))
                throw new DomainException("Elegibilidade não satisfeita: missão não concluída.");

            // Natural key uniqueness check
            if (_read.HasConcessionByNaturalKey(studentId, themeId, missionId, badgeSlug))
            {
                // Idempotent: do not duplicate, return a result indicating it already existed
                return new AwardResult { Granted = true, AlreadyExisted = true, Xp = XpAmount.Zero, Justification = "already_granted" };
            }

            // Bonus calculation
            var themeInfo = _read.GetThemeBonusInfo(themeId);
            var (xp, justification) = BonusPolicy.Calculate(now, themeInfo);

            var log = new RewardLog(studentId, themeId, missionId, badgeSlug, xp, "mission_completion", justification, now);

            try
            {
                _write.SaveConcessionAtomically(studentId, themeId, missionId, badgeSlug, xp, log, requestId);
                return new AwardResult { Granted = true, AlreadyExisted = false, Xp = xp, Justification = justification };
            }
            catch (Exception ex)
            {
                // Any failure must not leave partial effects (store should ensure atomicity).
                throw new DomainException("Falha ao persistir concessão: " + ex.Message);
            }
        }
    }
}
