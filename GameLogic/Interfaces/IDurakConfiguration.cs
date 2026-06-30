using GameLogic.Enums;

namespace GameLogic.Interfaces;

public interface IDurakConfiguration : IConfiguration
{
    DurakAttackMode getAttackMode();
    DurakDefenceMode getDefenceMode();
    DurakRulesControllMode getRulesControlMode();
}