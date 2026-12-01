 namespace ConsoleApp14
{
    // Интерфейс чтения характеристик персонажа (только свойства с get)
    public interface ICharacterInfo
    {
        string Name { get; }
        int Health { get; }
        int MaxHealth { get; }
        int MinDamage { get; }
        int MaxDamage { get; }
        bool IsAlive { get; }
        int HealthPercent { get; }
    }
}
