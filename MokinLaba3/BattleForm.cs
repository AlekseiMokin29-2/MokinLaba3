using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MokinLaba3
{
    public partial class BattleForm : Form
    {
        // Параметры, передаваемые из главной формы
        private int heroStrength;
        private int heroAgility;
        private int bossHealth = 100; // Здоровье босса

        // Генератор случайных чисел для критических ударов
        private readonly Random rnd = new Random();

        public BattleForm(int strength, int agility)
        {
            InitializeComponent();
            heroStrength = strength;
            heroAgility = agility;
            UpdateUI(); // Инициализируем отображение здоровья босса
        }

        // Обновление интерфейса (отображение здоровья босса)
        private void UpdateUI()
        {
            label1.Text = $"Здоровье босса: {bossHealth}";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Можно оставить пустым или добавить логику выделения героя
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Можно оставить пустым или добавить логику взаимодействия с боссом
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Обработчик клика по метке здоровья — пока пустой
        }

        // Кнопка "Ударить" — основной обработчик боя
        private void button1_Click(object sender, EventArgs e)
        {
            int baseDamage = heroStrength * 2; // Базовый урон = Сила * 2
            int damage = baseDamage;
            bool isCritical = false;

            // Расчёт шанса критического удара (зависит от Ловкости)
            int critChance = heroAgility; // Чем выше ловкость, тем выше шанс
            int roll = rnd.Next(1, 101); // Генерируем число от 1 до 100

            if (roll <= critChance)
            {
                damage *= 2;
                isCritical = true;
            }

            // Наносим урон боссу
            bossHealth -= damage;
            UpdateUI();

            // Логируем атаку в textBox1
            string attackLog = isCritical
                ? $"КРИТИЧЕСКИЙ УДАР! Нанесено {damage} урона."
                : $"Нанесено {damage} урона.";
            textBox1.AppendText(attackLog + Environment.NewLine);

            // Проверка победы
            if (bossHealth <= 0)
            {
                button1.Enabled = false; // Блокируем кнопку атаки
                textBox1.AppendText("БОСС ПОБЕЖДЁН!\n");
                MessageBox.Show("ПОБЕДА! Вы одолели главного босса!", "Победа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Обработчик изменения текста — пока пустой (можно использовать для прокрутки лога)
            textBox1.SelectionStart = textBox1.TextLength; // Автопрокрутка лога боя
        }
    }
}