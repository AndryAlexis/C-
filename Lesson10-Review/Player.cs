using character;

public class Player : Character {

    public Player(int health, string name) : base(health, name) {}

    public void RestoreHealth(int amount) {
        this.Health += amount;
    }

    public override void TakeDamage(int amount) {
        this.Health -= amount;
    }
}