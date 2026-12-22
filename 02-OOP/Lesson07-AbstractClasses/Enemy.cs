namespace Lesson07;

public class Enemy : Character {

    private int AttackPower = 8;
    public override void Initialize() {
        base.Initialize();
        base.Health = 40;
    }

    public override string GetStatus() {
        return "Enemy " + base.GetStatus();
    }

    public override int GetAttackPower() {
        return AttackPower;
    }
}