namespace laba3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double a = 0;
        private double b = 0;
        private string action = "";

        private void btn_num_click(object sender, EventArgs e)
        {
            textBox1.Text += ((Button)sender).Text;
        }

        private void btn_action_click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1.Text);
                action = ((Button)sender).Text;
            }
            catch
            {
                MessageBox.Show("Ошибка!");
            }
            textBox1.Clear();
        }
        private void btn_res_click(object sender, EventArgs e)
        {
            b = Convert.ToDouble(textBox1.Text);
            switch (action)
            {
                case "+":
                    textBox1.Text = (a + b).ToString();
                    break;
                case "-":
                    textBox1.Text = (a - b).ToString();
                    break;
                case "*":
                    textBox1.Text = (a * b).ToString();
                    break;
                case "/":
                    textBox1.Text = (a / b).ToString();
                    break;
                case "^":
                    textBox1.Text = (Math.Pow(a, b)).ToString();
                    break;
                case "log":
                    textBox1.Text = (Math.Log(a, b)).ToString();
                    break;
                case "sqrt":
                    textBox1.Text = (Math.Pow(a, 1/b)).ToString();
                    break;
            }
        }
    }
}