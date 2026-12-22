namespace Lesson06;

public class Player : Character, IHealable {
    public int Armor;
    
    public override void Initialize() {
        base.Initialize();
        this.Armor = 3;
    }

    public override void TakeDamage(int amount) {
        int realDamage = amount - this.Armor < 0 ? 0 : amount - this.Armor;
        base.TakeDamage(realDamage);
    }

    public void Heal(int amount) {
        this.Health += amount;
    }
}