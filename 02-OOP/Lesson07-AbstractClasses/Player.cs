namespace Lesson07;

public class Player : Character, IHealable {
    public int Armor;
    private int AttackPower = 12;
    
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

    public override int GetAttackPower() {
        return AttackPower;
    }
}