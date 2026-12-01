
using rabota15;

namespace ConsoleApp14
{
    // Управление боем: участники, ходы, проверка действий, результат боя и журнал
    public class Game
    {
        // Массив GameState: четыре состояния игры
        private static string[] GameState = { "NotStarted", "InProgress", "PlayerWon", "MonsterWon" };

        // Номера состояний в массиве GameState
        private const int NotStarted = 0;
        private const int InProgress = 1;
        private const int PlayerWon = 2;
        private const int MonsterWon = 3;

        // Начальные характеристики
        private const string PlayerName = "Герой";
        private const int PlayerMaxHealth = 100;
        private const int PlayerMinDamage = 6;
        private const int PlayerMaxDamage = 12;
        private const int PlayerHealAmount = 20;
        private const int SuperAttackMultiplier = 2;
        private const int MaxHeals = 3;

        private const string MonsterName = "Зомби";
        private const int MonsterMaxHealth = 80;
        private const int MonsterMinDamage = 5;
        private const int MonsterMaxDamage = 10;

        private List<string> history = new List<string>();
        private Player player = CreatePlayer();
        private Monster monster = CreateMonster();
        private int state = NotStarted;     // номер текущего состояния в массиве GameState
        private int healsUsed = 0;          // сколько раз уже лечились

        // Характеристики участников только для чтения
        public ICharacterInfo PlayerInfo
        {
            get { return player; }
        }

        public ICharacterInfo MonsterInfo
        {
            get { return monster; }
        }

        // Название текущего состояния игры
        public string StateName
        {
            get { return GameState[state]; }
        }

        // Сколько лечений осталось
        public int HealsLeft
        {
            get { return MaxHeals - healsUsed; }
        }

        // Обычная атака разрешена во время боя
        public bool CanAttack
        {
            get { return state == InProgress; }
        }

        // Лечение: во время боя, при неполном здоровье и если оно не использовано трижды
        public bool CanHeal
        {
            get { return state == InProgress && player.Health < player.MaxHealth && healsUsed < MaxHeals; }
        }

        // Супер-атака: во время боя, если она ещё не использована
        public bool CanSuperAttack
        {
            get { return state == InProgress && !player.IsSuperAttackUsed; }
        }

        // Копия журнала боя
        public List<string> GetHistory()
        {
            return new List<string>(history);
        }

        // Новая игра: участники с начальными характеристиками, очищенная история, активное состояние
        public void NewGame()
        {
            player = CreatePlayer();
            monster = CreateMonster();
            healsUsed = 0;

            history.Clear();
            history.Add("Новая битва началась!");
            state = InProgress;
        }

        // Обычная атака. Возвращает false, если действие недоступно
        public bool Attack()
        {
            if (!CanAttack)
                return false;

            int damage = Hit(player, monster);
            history.Add($"{player.Name} атакует и наносит {damage} урона.");

            FinishTurn();
            return true;
        }

        // Лечение (занимает ход). Возвращает false, если действие недоступно
        public bool Heal()
        {
            if (!CanHeal)
                return false;

            int healed = player.Heal();
            healsUsed++;
            history.Add($"{player.Name} лечится и восстанавливает {healed} здоровья.");

            FinishTurn();
            return true;
        }

        // Супер-атака (один раз за бой). Возвращает false, если действие недоступно
        public bool SuperAttack()
        {
            if (!CanSuperAttack)
                return false;
int damage = player.UseSuperAttack();
            monster.TakeDamage(damage);
            history.Add($"{player.Name} применяет супер-атаку и наносит {damage} урона.");

            FinishTurn();
            return true;
        }

        // Общий обычный удар: работает с любыми персонажами, различие даёт переопределённый GetAttackDamage
        private int Hit(Character attacker, Character target)
        {
            int damage = attacker.GetAttackDamage();
            target.TakeDamage(damage);
            return damage;
        }

        // Окончание хода: проверка монстра, ответный удар, проверка игрока
        private void FinishTurn()
        {
            if (!monster.IsAlive)
            {
                state = PlayerWon;
                history.Add($"{monster.Name} повержен. Победил {player.Name}!");
                return;
            }

            bool enraged = monster.IsEnraged;
            int damage = Hit(monster, player);

            if (enraged)
                history.Add($"{monster.Name} в ярости и наносит {damage} урона!");
            else
                history.Add($"{monster.Name} атакует и наносит {damage} урона.");

            if (!player.IsAlive)
            {
                state = MonsterWon;
                history.Add($"{player.Name} повержен. Победил {monster.Name}.");
            }
        }

        private static Player CreatePlayer()
        {
            return new Player(PlayerName, PlayerMaxHealth, PlayerMinDamage, PlayerMaxDamage,
                              PlayerHealAmount, SuperAttackMultiplier);
        }

        private static Monster CreateMonster()
        {
            return new Monster(MonsterName, MonsterMaxHealth, MonsterMinDamage, MonsterMaxDamage);
        }
    }
}