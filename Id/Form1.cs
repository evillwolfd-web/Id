using System.Data;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace Id
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //('Select * from Students')
        DataOperations _clsdo = new DataOperations();
        private void frmStudents_DataLoad(object sender, EventArgs e)
        {

            dgvStudents.DataSource = _clsdo.GetData("Select * from Students");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            _clsdo.SaveAll();
        }

        private void txtFind_Click(object sender, EventArgs e)
        {
            dgvStudents.DataSource = _clsdo.GetData("Select * from Students where Name like '%" + txt.Text + "%'");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            GetData("");
        }
        BindingSource bindingSource = new BindingSource();
        void GetData(string Condetion)
        {
            bindingSource.DataSource = _clsdo.GetData("Select * from Students" + Condetion);
            Gender.Text = $"{1} from {bindingSource.Count}";
            dgvStudents.DataSource= bindingSource;
            txtId.DataBindings.Add("Text", bindingSource, "Id");
            txtName.DataBindings.Add("Text", bindingSource, "Name");
            Gender.DataBindings.Add("Text", bindingSource, "Country");
            dtBirthDate.DataBindings.Add("Text", bindingSource, "BirthDate");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
