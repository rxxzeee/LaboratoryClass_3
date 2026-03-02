using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace LaboratoryClass_3
{
    public partial class Form1 : Form
    {
        
        private List<Cross> shapesList = new List<Cross>();
        private Color[] colors = { Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple, Color.Teal };

        public Form1()
        {
            InitializeComponent();
            
            this.DoubleBuffered = true;
            this.Paint += Form1_Paint;
            this.button1.Click += button1_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            int currentCount = Cross.InstanceCount;
            int sizeA = 50 + (currentCount * 15);
            int sizeB = 10 + (currentCount * 3);
            int posX = 80 + (currentCount * 60);
            int posY = 80 + (currentCount * 40);

            Color shapeColor = colors[currentCount % colors.Length];
            Cross newCross = new Cross(sizeA, sizeB, posX, posY, shapeColor);
            shapesList.Add(newCross);

            this.Text = $"Створено хрестів: {Cross.InstanceCount}";
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            foreach (Cross shape in shapesList)
            {
                shape.Draw(e.Graphics);
            }
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
