namespace WinFormsApp34
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int başlangıc, bitis;
            başlangıc = Convert.ToInt32(textBox1.Text);
            bitis = Convert.ToInt32(textBox2.Text);
            for (int i = başlangıc; i <= bitis; i++)//şartların for parantezinin içinde olup olmadığına dikkat et 
            {
                if (radioButton1.Checked == true)
                {
                    if (i % 3 == 0)
                    {
                        listBox1.Items.Add("3'e bölünenler=" + i.ToString() + "\n");
                   }
                }
                else if (radioButton2.Checked == true && i % 5 == 0)
                {
                    label3.Text += "5'e bölünenler=" + i.ToString() + "\n";

                }
                else if (radioButton3.Checked == true)
                {
                    if (i % 8 == 0)
                    {
                        label4.Text += "8'e bölünenler=" + i.ToString() + "\n";

                    }



                }

            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

