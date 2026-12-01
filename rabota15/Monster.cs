namespace ConsoleApp14
{
    // Монстр: при здоровье не выше половины максимума бьёт максимальным уроном
    public class Monster : Character
    {
        public Monster(string name, int maxHealth, int minDamage, int maxDamage)
            : base(name, maxHealth, minDamage, maxDamage)
        {
        }

        // Здоровье не выше половины максимума: монстр в ярости
        public bool IsEnraged
        {
            get { return Health * 2 <= MaxHealth; }
        }

        public override int GetAttackDamage()
        {
            if (IsEnraged)
                return MaxDamage;

            return base.GetAttackDamage();
        }
    }
}