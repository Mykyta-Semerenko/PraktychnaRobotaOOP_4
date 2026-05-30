namespace WinFormsApp1
{
    public partial class frmClasses : Form
    {
        public frmClasses()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            Person new_person;

            if (NameBox.Text == "")
            {
                MessageBox.Show("Ââåä³òü ³ì'ÿ");
                return;
            }

            if (AgeBox.Text != "")
            {
                if (ProfessionBox.Text != "")
                {
                    new_person = new Person(
                        NameBox.Text,
                        Convert.ToInt32(AgeBox.Text),
                        ProfessionBox.Text);
                }
                else
                {
                    new_person = new Person(
                        NameBox.Text,
                        Convert.ToInt32(AgeBox.Text));
                }
            }
            else
            {
                if (ProfessionBox.Text != "")
                {
                    new_person = new Person(
                        NameBox.Text,
                        0,
                        ProfessionBox.Text);
                }
                else
                {
                    new_person = new Person(NameBox.Text);
                }
            }

            ResultBox.Text += new_person.GetInformation() + Environment.NewLine;
        }
    }
}
