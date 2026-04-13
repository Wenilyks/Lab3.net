using System.Drawing;

namespace Lab3_OOP
{
    public class Smailik
    {
        // Статичне поле для підрахунку екземплярів [cite: 558]
        public static int Kilkist { get; set; } = 0; 

        // Поля розмірів  та координат
        public int Rface { get; set; }
        public int Reye { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        // Конструктор без параметрів (створює екземпляр зі значенням 0) 
        public Smailik()
        {
            Rface = 0;
            Reye = 0;
            X = 0;
            Y = 0;
        }

        // Конструктор з параметрами (відповідні значення R і r) 
        public Smailik(int rFace, int rEye, int x, int y)
        {
            Rface = rFace;
            Reye = rEye;
            X = x;
            Y = y;
        }

        public void Draw(Graphics g)
        {
            if (Rface <= 0) return; // Якщо радіус 0, не малюємо

            Pen pen = new Pen(Color.Black, 2);
            Brush bFace = new SolidBrush(Color.Yellow);
            Brush bEye = new SolidBrush(Color.Blue);
            Brush bNose = new SolidBrush(Color.Red);

            // Обличчя
            g.DrawEllipse(pen, X - Rface, Y - Rface, 2 * Rface, 2 * Rface);
            g.FillEllipse(bFace, X - Rface, Y - Rface, 2 * Rface, 2 * Rface);

            // Ліве око
            g.DrawEllipse(pen, X - 4 * Reye, Y - 2 * Reye, 2 * Reye, 2 * Reye);
            g.FillEllipse(bEye, X - 4 * Reye, Y - 2 * Reye, 2 * Reye, 2 * Reye);

            // Праве око
            g.DrawEllipse(pen, X + 2 * Reye, Y - 2 * Reye, 2 * Reye, 2 * Reye);
            g.FillEllipse(bEye, X + 2 * Reye, Y - 2 * Reye, 2 * Reye, 2 * Reye);

            // Ніс
            g.DrawEllipse(pen, X - 2 * Reye, Y, 4 * Reye, 2 * Reye);
            g.FillEllipse(bNose, X - 2 * Reye, Y, 4 * Reye, 2 * Reye);

            // Рот
            g.DrawLine(pen, X - 4 * Reye, Y + 3 * Reye, X + 4 * Reye, Y + 3 * Reye);
        }
    }
}