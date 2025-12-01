using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zadatak2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string linija;
            StreamReader sr = new StreamReader("ucenici.txt");
            linija = sr.ReadLine();
            List<string> lstStr = new List<string>();
            while (linija != null)
            {
                linija = linija.Replace("|", " "); 
                lstStr.Add(linija);
                linija = sr.ReadLine();
            }
            lstBox1.DataSource = lstStr;

            sr.Close();
        }

        private void btnObrisi3_Click(object sender, EventArgs e)
        {
            
        }
    }
}
