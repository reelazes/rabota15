namespace ConsoleApp14
{
    // Абстрактный базовый класс персонажа: общие характеристики, получение урона, расчёт случайного урона
    public abstract class Character : ICharacterInfo
    {
        private static Random random = new Random();

        public string Name { get; }
        public int MaxHealth { get; }
        public int Health { get; protected set; }
        public int MinDamage { get; }
        public int MaxDamage { get; }

        // Жив ли персонаж
        public bool IsAlive
        {
            get { return Health > 0; }
        }

        // Процент оставшегося здоровья
        public int HealthPercent
        {
            get { return Health * 100 / MaxHealth; }
        }

        protected Character(string name, int maxHealth, int minDamage, int maxDamage)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя персонажа не может быть пустым.");
            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть положительным.");
            if (minDamage <= 0 || maxDamage < minDamage)
                throw new ArgumentException("Границы урона заданы неверно.");

            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            MinDamage = minDamage;
            MaxDamage = maxDamage;
        }

        // Получение урона: здоровье не опускается ниже нуля
        public void TakeDamage(int damage)
        {
            if (damage < 0)
                throw new ArgumentException("Урон не может быть отрицательным.");

            Health = Health - damage;

            if (Health < 0)
                Health = 0;
        }

        // Общий расчёт случайного обычного урона (границы включительно)
        protected int GetRandomDamage()
        {
            return random.Next(MinDamage, MaxDamage + 1);
        }

        // Урон обычной атаки, наследники могут переопределить
        public virtual int GetAttackDamage()
        {
            return GetRandomDamage();
        }
    }
}