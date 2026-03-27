using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pr15_Laptev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        Vector GetVectorA()
        {
            double x1 = Convert.ToDouble(textBox1.Text);
            double y1 = Convert.ToDouble(textBox2.Text);
            double z1 = Convert.ToDouble(textBox3.Text);
            double x2 = Convert.ToDouble(textBox4.Text);
            double y2 = Convert.ToDouble(textBox5.Text);
            double z2 = Convert.ToDouble(textBox6.Text);

            return new Vector(x1, y1, z1, x2, y2, z2);
        }

        Vector GetVectorB()
        {
            double x1 = Convert.ToDouble(textBox12.Text);
            double y1 = Convert.ToDouble(textBox11.Text);
            double z1 = Convert.ToDouble(textBox10.Text);
            double x2 = Convert.ToDouble(textBox9.Text);
            double y2 = Convert.ToDouble(textBox8.Text);
            double z2 = Convert.ToDouble(textBox7.Text);

            return new Vector(x1, y1, z1, x2, y2, z2);
        }

        void ShowError()
        {
            MessageBox.Show("Проверь ввод чисел", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        void Error()
        {
            if (textBox1.Text == string.Empty || textBox2.Text == string.Empty || textBox3.Text == string.Empty || textBox4.Text == string.Empty || textBox5.Text == string.Empty || textBox6.Text == string.Empty || textBox7.Text == string.Empty || textBox8.Text == string.Empty || textBox9.Text == string.Empty || textBox10.Text == string.Empty || textBox11.Text == string.Empty || textBox12.Text == string.Empty)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
        }

        private void сложениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Vector a = GetVectorA();
                Vector b = GetVectorB();

                Vector c = a.Add(b);

                textBox13.Text =
                    "A = " + a.ToString() +
                    "\n B = " + b.ToString() +
                    "\n A + B = " + c.ToString();
            }
            catch
            {
                ShowError();
            }
        }

        private void вычитаниеToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                //Error();
                Vector a = GetVectorA();
                Vector b = GetVectorB();

                Vector c = a.Sub(b);

                textBox13.Text =
                    "A = " + a.ToString() +
                    "\n B = " + b.ToString() +
                    "\n A - B = " + c.ToString();
            }
            catch
            {
                ShowError();
            }
        }

        private void скалярноеПроизвToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //Error();
                Vector a = GetVectorA();
                Vector b = GetVectorB();

                double r = a.Scalar(b);

                textBox13.Text =
                    "A = " + a.ToString() +
                    " B = " + b.ToString() +
                    "\n A * B = " + r;
            }
            catch
            {
                ShowError();
            }
        }

        private void длинаВектораАToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Error();

                Vector a = GetVectorA();

                double r = a.GetLength();

                textBox13.Text =
                    "A = " + a.ToString() +
                    "\n Длина A = " + r;
            }
            catch
            {
                ShowError();
            }
        }

        private void длинаВектораВToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                //Error();
                Vector b = GetVectorB();

                double r = b.GetLength();

                textBox13.Text =
                    "B = " + b.ToString() +
                    "\n Длина B = " + r;
            }
            catch
            {
                ShowError();
            }
        }

        private void косинусУглаToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Error();
                Vector a = GetVectorA();
                Vector b = GetVectorB();

                double r = a.CosAngle(b);

                textBox13.Text =
                    "A = " + a.ToString() +
                    "\n B = " + b.ToString() +
                    "\n cos угла = " + r;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";

            textBox7.Text = "";
            textBox8.Text = "";
            textBox9.Text = "";
            textBox10.Text = "";
            textBox11.Text = "";
            textBox12.Text = "";

            textBox13.Text = "";
        }
    }
}

