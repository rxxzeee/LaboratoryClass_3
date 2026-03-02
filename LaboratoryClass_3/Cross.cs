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
        
        public static int InstanceCount { get; private set; } = 0;

        
        public int A { get; set; } 
        public int B { get; set; } 
        public int X { get; set; } 
        public int Y { get; set; } 
        public Color CrossColor { get; set; }

        
        public Cross()
        {
            A = 0;
            B = 0;
            X = 0;
            Y = 0;
            CrossColor = Color.Black;
            InstanceCount++; 
        }

       
        public Cross(int a, int b, int x, int y, Color color)
        {
            A = a;
            B = b;
            X = x;
            Y = y;
            CrossColor = color;
            InstanceCount++; 
        }

       
        public void Draw(Graphics g)
        {
            
            if (A <= 0 || B <= 0) return;

            using (SolidBrush brush = new SolidBrush(CrossColor))
            {
                
                g.FillRectangle(brush, X - A / 2, Y - B / 2, A, B);

                
                g.FillRectangle(brush, X - B / 2, Y - A / 2, B, A);
            }
        }
    }
}
