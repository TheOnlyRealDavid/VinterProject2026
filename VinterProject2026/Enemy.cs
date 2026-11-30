using System;

namespace VinterProject2026;

public class Enemy : Character
{
    public int GainExperience; // här sätter jag hur mycker exp en fiende ger när den dör

    public Enemy(string name, int stamina, int damage, int attackspeed, int attackrange, int gainExperience, bool isBoss) : base(name, stamina, damage, attackspeed, attackrange)
    {
        GainExperience = gainExperience;

    }
}
