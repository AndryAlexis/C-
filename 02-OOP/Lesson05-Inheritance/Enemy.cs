namespace Lesson05;

public class Enemy : Character {
    public override void Initialize() {
        base.Initialize();
        base.Health = 40;
    }

    public override string GetStatus() {
        return "Enemy " + base.GetStatus();
    }
}