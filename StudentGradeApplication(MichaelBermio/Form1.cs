using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication_MichaelBermio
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

                double eng = Convert.ToDouble(englishbox.Text);
                double math = Convert.ToDouble(mathbox.Text);
                double sci = Convert.ToDouble(sciencebox.Text);
                double fil = Convert.ToDouble(filipinobox.Text);
                double his = Convert.ToDouble(historybox.Text);


                double average = (eng + math + sci + fil + his) / 5;


                labelStatus.Text = (average >= 75.00) ? "The student passed." : "The student failed.";


                labelAverage.Text = "The general average of " + namebox.Text + " is " + average.ToString("F2") + ".";
            }
            catch (FormatException)
            {

                MessageBox.Show("Please enter valid numbers in all grade fields.");
            }
        }
    }
}



 

  
