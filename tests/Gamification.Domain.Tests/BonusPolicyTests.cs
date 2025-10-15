using System;
using Xunit;
using Gamification.Domain.Policies;
using Gamification.Domain.Ports;

namespace Gamification.Domain.Tests
{
    public class BonusPolicyTests
    {
        [Fact]
        public void Calculate_returns_full_bonus_when_before_full_end()
        {
            var now = DateTimeOffset.UtcNow;
            var info = new ThemeBonusInfo(now.AddDays(-1), now.AddDays(1), now.AddDays(5), 10, 50, 25);
            var (xp, just) = BonusPolicy.Calculate(now, info);
            Assert.Equal(50, xp.Amount);
            Assert.Equal("bonus_full", just);
        }

        [Fact]
        public void Calculate_returns_reduced_between_full_and_final()
        {
            var now = DateTimeOffset.UtcNow;
            var info = new ThemeBonusInfo(now.AddDays(-10), now.AddDays(-1), now.AddDays(2), 10, 50, 25);
            var (xp, just) = BonusPolicy.Calculate(now, info);
            Assert.Equal(25, xp.Amount);
            Assert.Equal("bonus_reduced", just);
        }

        [Fact]
        public void Calculate_returns_no_bonus_after_final()
        {
            var now = DateTimeOffset.UtcNow;
            var info = new ThemeBonusInfo(now.AddDays(-10), now.AddDays(-5), now.AddDays(-1), 10, 50, 25);
            var (xp, just) = BonusPolicy.Calculate(now, info);
            Assert.Equal(0, xp.Amount);
            Assert.Equal("no_bonus", just);
        }
    }
}
