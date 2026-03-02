using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratoryClass_3
{
    public class Cross
    {
        // 3. Статичне поле для підрахунку кількості примірників
        public static int InstanceCount { get; private set; } = 0;

        // 4. Поля, що задають геометричні розміри, колір та координати
        public int A { get; set; } // Довжина перекладин (загальний розмір хреста)
        public int B { get; set; } // Товщина перекладин
        public int X { get; set; } // Координата центру по X
        public int Y { get; set; } // Координата центру по Y
        public Color CrossColor { get; set; }

        // 2.b Конструктор без параметрів (задає розміри 0)
        public Cross()
        {
            A = 0;
            B = 0;
            X = 0;
            Y = 0;
            CrossColor = Color.Black;
            InstanceCount++; // Збільшуємо лічильник
        }

        // 2.b та 5. Конструктор з параметрами
        public Cross(int a, int b, int x, int y, Color color)
        {
            A = a;
            B = b;
            X = x;
            Y = y;
            CrossColor = color;
            InstanceCount++; // Збільшуємо лічильник
        }

        // Метод для малювання хреста на формі
        public void Draw(Graphics g)
        {
            // Якщо розміри дорівнюють 0, нічого не малюємо
            if (A <= 0 || B <= 0) return;

            using (SolidBrush brush = new SolidBrush(CrossColor))
            {
                // Хрест складається з двох прямокутників, що перетинаються
                // Горизонтальний прямокутник
                g.FillRectangle(brush, X - A / 2, Y - B / 2, A, B);

                // Вертикальний прямокутник
                g.FillRectangle(brush, X - B / 2, Y - A / 2, B, A);
            }
        }
    }
}
