using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ámdba
{
    public partial class Form1 : Form
    {
        Cl[] cst = new Cl[1000];
        int numbers = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            String name = textBox1.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String name = textBox1.Text; // fullname
            String Numbers = textBox2.Text; // number
            String customertype = comboBox1.SelectedItem.ToString();
            int NUmberoflastmonths = Convert.ToInt32(textBox3.Text);
            int NUmberofthismonths = Convert.ToInt32(textBox4.Text);

            Cl cs = new Cl(name, Numbers, customertype, NUmberoflastmonths, NUmberofthismonths);
            
            cst[numbers] = cs;
            textBox5.Text = cs.getmoney().ToString();
            numbers++;
        }
        private void outside()
        {
            listView1.Items.Clear();
            List<ListViewItem> list = new List<ListViewItem>();
            for (int i = 0; i < numbers; i++)
            {
                ListViewItem row = new ListViewItem(cst[i].getnumber());
                row.SubItems.Add(cst[i].getfullname());
                row.SubItems.Add(cst[i].getcustomertype());
                row.SubItems.Add(cst[i].getnumberoflastmonth().ToString());
                row.SubItems.Add(cst[i].getnumberofthismonth().ToString());
                row.SubItems.Add(cst[i].getmoney().ToString());
                listView1.Items.Add(row);
                list.Add(row); Console.WriteLine("nhap vao tai day ");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            outside();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.ReadOnly = false;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            textBox4.ReadOnly = false;
            comboBox1.Enabled = true;

            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem row = listView1.SelectedItems[0];
                textBox2.Text = row.SubItems[0].Text;
                textBox1.Text = row.SubItems[1].Text;
                comboBox1.Text = row.SubItems[2].Text;
                textBox3.Text = row.SubItems[3].Text;
                textBox4.Text = row.SubItems[4].Text;

                MessageBox.Show("Numbers did update!", "okay");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearFormControls();
        }
        private void ClearFormControls()
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
                else if (control is RadioButton radioButton)
                {
                    radioButton.Checked = false;
                }
                // Nếu có GroupBox, Panel... cần duyệt sâu hơn
            }
        }
        private void ClearAllControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox textBox)
                    textBox.Clear();
                else if (control is ComboBox comboBox)
                    comboBox.SelectedIndex = -1;
                else if (control is CheckBox checkBox)
                    checkBox.Checked = false;
                else if (control is RadioButton radioButton)
                    radioButton.Checked = false;
                else if (control.HasChildren)
                    ClearAllControls(control); // đệ quy
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear(); // Xóa toàn bộ
                                     // Hoặc
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]); // Xóa dòng được chọn
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
