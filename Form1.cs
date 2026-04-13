using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab3_OOP
{
    public partial class Form1 : Form
    {
        int currentRface = 50;
        int currentX = 50;
        int currentY = 150;
        Button btnDraw; 

        public Form1()
        {
            InitializeComponent();
            
            // Налаштування самої форми
            this.Text = "Лабораторна 3 - Смайліки";
            this.Width = 800;
            this.Height = 600;
            // Програмне створення кнопки [cite: 561]
            btnDraw = new Button();
            btnDraw.Text = "Додати смайлік";
            btnDraw.Location = new Point(650, 20);
            btnDraw.Size = new Size(120, 40);
            btnDraw.Click += new EventHandler(button1_Click); // прив'язка події кліку
            
            this.Controls.Add(btnDraw);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Радіус очей обчислюємо пропорційно для гарного вигляду
            int currentReye = currentRface / 7;

            // Створюємо смайлик через конструктор з параметрами [cite: 560]
            Smailik smile = new Smailik(currentRface, currentReye, currentX, currentY);
            
            // Збільшуємо статичний лічильник
            Smailik.Kilkist++;

            // Малюємо [cite: 562]
            Graphics g = this.CreateGraphics();
            smile.Draw(g);

            // Змінюємо параметри (розмір, розташування) для наступного примірника [cite: 563]
            currentRface += 10;
            currentX += 25; 
            currentY += 10;

            // Виводимо кількість у заголовок вікна
            this.Text = $"Кількість примірників: {Smailik.Kilkist}";
        }
    }
}