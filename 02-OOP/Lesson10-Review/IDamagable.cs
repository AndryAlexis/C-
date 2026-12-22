namespace character;

public interface IDamagable {

    public void TakeDamage(int amount);
    public void DoesDamage(IDamagable damagable, int amount);
}