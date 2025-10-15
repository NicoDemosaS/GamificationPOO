using System;

namespace Gamification.Domain.Model
{
    public sealed record XpAmount(int Amount)
    {
        public static XpAmount Zero => new XpAmount(0);
    }
}
