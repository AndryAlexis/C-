namespace Lesson08;
public class Crate : IDamageable {
    public int Durability = 20;

    public Crate(int durability) {
        Durability = durability;
    }

    public void TakeDamage(int amount) {
        Durability = Durability - amount > 0 ? Durability - amount : 0;
    }

    public string GetStatus() {
        return "Crate: " + Durability + " HP";
    }
}