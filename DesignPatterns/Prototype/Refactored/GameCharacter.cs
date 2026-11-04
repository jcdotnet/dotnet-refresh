using Prototype.Refactored.Interfaces;

namespace Prototype.Refactored
    ;
public class GameCharacter : IPrototype<GameCharacter>
{
    public required string Name { get; set; }
    public int Health { get; set; }
    public int Strength { get; set; }

    public string? Weapon { get; set; }

    public GameCharacter Clone()
    {
        return new GameCharacter
        {
            Name = Name,
            Health = Health,
            Strength = Strength,
            Weapon = Weapon
        };
    }
}
