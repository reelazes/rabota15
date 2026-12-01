
using System;
using System.Linq;
using Microsoft.Maui.Controls;
using ConsoleApp14;

namespace rabota15
{
    public partial class MainPage : ContentPage
    {
        private Game game;

        public MainPage()
        {
            InitializeComponent();

            game = new Game();

            UpdateInterface();
        }

        // Начало новой игры
        private void NewGameButton_Clicked(object sender, EventArgs e)
        {
            game.NewGame();

            UpdateInterface();
            UpdateBattleLog();
        }

        // Атака
        private void AttackButton_Clicked(object sender, EventArgs e)
        {
            if (game.Attack())
            {
                UpdateInterface();
                UpdateBattleLog();
            }
        }

        // Лечение
        private void HealButton_Clicked(object sender, EventArgs e)
        {
            if (game.Heal())
            {
                UpdateInterface();
                UpdateBattleLog();
            }
        }

        // Супер-атака
        private void SuperAttackButton_Clicked(object sender, EventArgs e)
        {
            if (game.SuperAttack())
            {
                UpdateInterface();
                UpdateBattleLog();
            }
        }

        // Обновление характеристик персонажей
        private void UpdateInterface()
        {
            var player = game.PlayerInfo;
            var monster = game.MonsterInfo;

            PlayerNameLabel.Text = player.Name;

            PlayerHealthLabel.Text =
                $"{player.Health} / {player.MaxHealth}";

            PlayerHealthBar.Progress =
                (double)player.Health / player.MaxHealth;

            PlayerPowerLabel.Text =
                $"Сила: {player.MinDamage}-{player.MaxDamage}";

            MonsterNameLabel.Text = monster.Name;

            MonsterHealthLabel.Text =
                $"{monster.Health} / {monster.MaxHealth}";

            MonsterHealthBar.Progress =
                (double)monster.Health / monster.MaxHealth;

            MonsterPowerLabel.Text =
                $"Сила: {monster.MinDamage}-{monster.MaxDamage}";

            // Доступность кнопок
            AttackButton.IsEnabled = game.CanAttack;
            HealButton.IsEnabled = game.CanHeal;
            SuperAttackButton.IsEnabled = game.CanSuperAttack;
        }

        // Вывод истории боя
        private void UpdateBattleLog()
        {
            BattleLogLabel.Text = string.Join(
                Environment.NewLine,
                game.GetHistory()
            );
        }
    }
}
