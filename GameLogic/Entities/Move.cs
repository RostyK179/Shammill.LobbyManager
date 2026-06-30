using GameLogic.Enums;

namespace GameLogic;



public class Move
{
    public int moveSequence { get; set; }
    
    public Guid ActivePlayerId { get; set; }
    public Player ActivePlayer { get; set; }
    
    public Guid? PassivePlayerId { get; set; }
    public Player PassivePlayer { get; set; }
    
    public MoveType MoveType { get; set; }
    
}