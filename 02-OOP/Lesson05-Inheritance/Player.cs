namespace Lesson05;

public class Player : Character {
    public int Armor;
    
    public override void Initialize() {
        base.Initialize();
        this.Armor = 3;
    }

    public override void TakeDamage(int amount) {
        int realDamage = amount - this.Armor < 0 ? 0 : amount - this.Armor;
        base.TakeDamage(realDamage);
    }
}