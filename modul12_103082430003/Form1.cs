namespace modul12_103082430003
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int inputA = int.Parse(tbAngka.Text);
                int inputB = int.Parse(tbPangkat.Text);

                Perpangkatan hitung = new Perpangkatan();

                int hasil = hitung.CariNilaiPangkat(inputA, inputB);

                label1.Text = hasil.ToString();
            }
            catch (FormatException)
            {
                label1.Text = "Input harus berupa angka!";
            }

        }
    }
}
