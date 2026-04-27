using PR_18._1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void справкаToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutProgramm aboutProgramm = new AboutProgramm();
            aboutProgramm.Show();
        }
    }
}
class Telefon
{
    static void Main(string[] args)
    {
        Dictionary<string, string> mydict = new Dictionary<string, string>()
        {
            ["89211783570"] = "Артемида",
            ["81893580102"] = "X Æ A-Xii",
            ["8921378421"] = "Вадим"
        };
        Console.WriteLine("Практическая работа №3");
        Console.Write("Вот информация про имена: ");
        string userkey = Console.ReadLine();
        string value = "";
        if (mydict.TryGetValue(userkey, out value)) {
            {
                Console.WriteLine($"B {userkey} доступные номера телефона: ");
            }
            Console.ReadKey();
        }
    }
}