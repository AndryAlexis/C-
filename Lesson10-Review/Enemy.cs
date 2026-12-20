using character;

public class Enemy : Character {
    public Enemy(int health, string name) : base(health, name)  {}

    public override void TakeDamage(int amount) {
        this.Health -= amount;
    }

    public override void DoesDamage(IDamagable damagable, int amount) {
        int extraDamage = 5;
        damagable.TakeDamage(amount + extraDamage);
    }
}