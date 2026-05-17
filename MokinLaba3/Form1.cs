using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MokinLaba3
{
    public partial class Form1 : Form
    {
        private int strength = 0;
        private int agility = 0;
        private int gold = 0;
        private int energy = 10;

        // Словарь предметов и их эффектов
        private readonly Dictionary<string, (int strengthBonus, int agilityBonus, int price)> items = new Dictionary<string, (int, int, int)>
        {
            { "Гантели", (5, 0, 50) },
            { "Витамины", (0, 3, 30) },
            { "Штанга", (10, 0, 100) },
            { "Протеин", (2, 2, 40) }
        };

        public Form1()
        {
            InitializeComponent();
            InitializeShop();
            UpdateUI();
        }

        private void InitializeShop()
        {
            foreach (var item in items.Keys)
                comboBox1.Items.Add(item);
        }

        private void UpdateUI()
        {
            label1.Text = $"Сила: {strength}";
            label2.Text = $"Ловкость: {agility}";
            label3.Text = $"Золото: {gold}";
            label4.Text = $"Энергия: {energy}";

            // Блокировка кнопок при отсутствии энергии
            button1.Enabled = energy > 0; // Тренироваться
            button2.Enabled = energy > 0; // Работать
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            strength++;
            energy--;
            UpdateUI();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gold += 10;
            energy--;
            UpdateUI();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is string selectedItem)
            {
                var (_, _, price) = items[selectedItem];
                label5.Text = $"Цена: {price}";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is string selectedItem)
            {
                var (strengthBonus, agilityBonus, price) = items[selectedItem];

                if (gold >= price)
                {
                    strength += strengthBonus;
                    agility += agilityBonus;
                    gold -= price;
                    UpdateUI();
                    MessageBox.Show($"Вы купили {selectedItem}!");
                }
                else
                {
                    MessageBox.Show("Недостаточно золота!");
                }
            }
            else
            {
                MessageBox.Show("Выберите предмет!");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var battleForm = new BattleForm(strength, agility);
            battleForm.Show();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (energy > 0)
            {
                energy--;
                UpdateUI();
            }

            if (energy == 0)
            {
                timer1.Stop();
                MessageBox.Show("Энергия закончилась! Отдохните.");
            }
        }
    }
}
