using System;
using Gamification.Domain.Model;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Policies
{
    public sealed class BonusPolicy
    {
        public static (XpAmount xp, string justification) Calculate(DateTimeOffset now, ThemeBonusInfo? info)
        {
            if (info is null) return (XpAmount.Zero, "no-theme-info");

            var start = info.BonusStartDate;
            var fullEnd = info.BonusFullWeightEndDate;
            var final = info.BonusFinalDate;

            // If dates invalid, throw configuration error
            if (start != null && final != null && start > final)
                throw new InvalidOperationException("Invalid bonus window configuration: start > final");

            if (fullEnd != null && now <= fullEnd)
            {
                return (new XpAmount(info.XpFullWeight), "bonus_full");
            }

            if (final != null && fullEnd != null && now > fullEnd && now <= final)
            {
                return (new XpAmount(info.XpReducedWeight), "bonus_reduced");
            }

            if (final != null && now > final)
            {
                return (XpAmount.Zero, "no_bonus");
            }

            // If dates not set, return base xp as default behavior
            return (new XpAmount(info.XpBase), "base_xp");
        }
    }
}
