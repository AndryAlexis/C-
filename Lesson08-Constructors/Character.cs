namespace Lesson08;

public abstract class Character : IDamageable {
    public string Name = "";
    public int Health;

    public Character(string name, int health) {
        Name = name;
        Health = health;
    }

    public virtual void TakeDamage(int amount) {
        int damageTaken = this.Health - amount;
        this.Health = damageTaken > 0 ? damageTaken : 0;
    }

    public virtual string GetStatus() {
        return this.Name + ": " + this.Health + " HP";
    }

    public abstract int GetAttackPower();

    public string Attack(IDamageable target) {
        target.TakeDamage(GetAttackPower());
        return Name + " attacks for " + GetAttackPower();
    }
}