namespace Lesson06;
public class Crate : IDamageable {
    public int Durability = 20;

    public void TakeDamage(int amount) {
        Durability -= Durability - amount > 0 ? Durability - amount : 0;
    }

    public string GetStatus() {
        return "Crate: " + Durability + " HP";
    }
}