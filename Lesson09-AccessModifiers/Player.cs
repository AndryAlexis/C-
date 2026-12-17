namespace Lesson09;

public class Player : Character, IHealable {
    public int Armor { get; private set; }
    private int attackPower = 12;
    
    public Player(string name) : base(name, 100) {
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
        return attackPower;
    }
}