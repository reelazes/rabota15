namespace ConsoleApp14
{
    // Игрок: лечение и супер-атака
    public class Player : Character
    {
        public int HealAmount { get; }                      // величина лечения
        public int SuperAttackMultiplier { get; }           // коэффициент супер-атаки
        public bool IsSuperAttackUsed { get; private set; } // признак использования супер-атаки

        public Player(string name, int maxHealth, int minDamage, int maxDamage, int healAmount, int superAttackMultiplier)
            : base(name, maxHealth, minDamage, maxDamage)
        {
            if (healAmount <= 0)
                throw new ArgumentException("Величина лечения должна быть положительной.");
            if (superAttackMultiplier <= 0)
                throw new ArgumentException("Коэффициент супер-атаки должен быть положительным.");

            HealAmount = healAmount;
            SuperAttackMultiplier = superAttackMultiplier;
        }

        // Восстановление здоровья: не больше HealAmount и не выше максимума. Возвращает восстановленное значение
        public int Heal()
        {
            int healed = HealAmount;

            if (healed > MaxHealth - Health)
                healed = MaxHealth - Health;

            Health = Health + healed;
            return healed;
        }

        // Расчёт супер-атаки: удвоенный случайный обычный урон, использование отмечается
        public int UseSuperAttack()
        {
            if (IsSuperAttackUsed)
                throw new InvalidOperationException("Супер-атака уже использована.");

            IsSuperAttackUsed = true;
            return GetAttackDamage() * SuperAttackMultiplier;
        }
    }
}