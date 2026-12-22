namespace Lesson09;

public class Enemy : Character {

    private int attackPower = 8;

    public Enemy(string name) : base(name, 40) {
        
    }

    public override string GetStatus() {
        return "Enemy " + base.GetStatus();
    }

    public override int GetAttackPower() {
        return attackPower;
    }
}