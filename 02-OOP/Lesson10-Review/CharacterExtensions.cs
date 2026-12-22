using character;

public static class CharacterExtensions {
    public static string CurrentState(this Character character) {
        return character.IsAlive ? 
        character.Name + " is alive with " + character.Health + " health points" : 
        character.Name + " is dead.";
    }
}