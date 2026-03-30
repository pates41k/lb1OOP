namespace lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTask1_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(tbX.Text);

                double result = Math.Log(Math.Abs(Math.Cos(x))) / Math.Log(1 + x * x);

                lblResult.Text = result.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Помилка вводу!");
            }
        }

        private void btnTask2_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(tbA.Text);
                double b = Convert.ToDouble(tbB.Text);
                double g = Convert.ToDouble(tbG.Text);

                double s = 0.5 * a * b * Math.Sin(g);

                lblTask2.Text = "Площа: " + s.ToString("F3");
            }
            catch
            {
                MessageBox.Show("Помилка вводу!");
            }
        }

        private void btnTask3_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(tbA1.Text);
                double b = Convert.ToDouble(tbB1.Text);
                double c = Convert.ToDouble(tbC1.Text);
                double d = Convert.ToDouble(tbD1.Text);

                bool res = (a / b) == (c / d);

                lblTask3.Text = res.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка вводу!");
            }
        }

        private void btnTask4_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(tbX1.Text);
                double b = Convert.ToDouble(tbX2.Text);
                double c = Convert.ToDouble(tbX3.Text);

                bool res = (a + b > 0) || (a + c > 0) || (b + c > 0);

                lblTask4.Text = res.ToString();
            }
            catch
            {
                MessageBox.Show("Помилка вводу!");
            }
        }
        private void btnTask5_Click(object sender, EventArgs e)
        {
            for (int age = 100; age <= 150; age++)
            {
                int c1 = age / 100;
                int c2 = (age / 10) % 10;
                int c3 = age % 10;

                int sum = c1 * c1 + c2 * c2 + c3 * c3;

                for (int day = 1; day <= 31; day++)
                {
                    if (sum + day == age)
                    {
                        MessageBox.Show("Вік довгожителя: " + age + "\nДень народження: " + day);
                        return;
                    }
                }
            }

            MessageBox.Show("Рішення не знайдено");
        }

        private void btnTask6_Click(object sender, EventArgs e)
        {
            int[] a = { 1, -2, 3, 0, -5 };
            int[] b = { 2, 4, 6, 8, 10 };

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] <= 0)
                    b[i] = b[i] * 10;
                else
                    b[i] = 0;
            }

            lblTask6.Text = "Новий масив b: " + string.Join(", ", b);
        }

            private void btnTask7_Click(object sender, EventArgs e)
        {
            string s = tbString.Text;
            int count = 0;

            for (int i = 0; i < s.Length - 2; i++)
            {
                if (s.Substring(i, 3) == "abc")
                    count++;
            }

            lblTask7.Text = "Кількість 'abc': " + count;
        }
    }
}
