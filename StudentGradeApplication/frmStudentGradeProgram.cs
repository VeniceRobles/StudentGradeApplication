using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void aveButton_Click(object sender, EventArgs e)
        {
            double average = (Convert.ToDouble(eBox.Text) +
                  Convert.ToDouble(mBox.Text) +
                  Convert.ToDouble(sBox.Text) +
                  Convert.ToDouble(fBox.Text) +
                  Convert.ToDouble(hBox.Text)) / 5;

            resultLabel.Text = (average >= 75 ? " The student passed." : " The student failed.");
            totalLabel.Text = "The general average of " + nameBox.Text + " is " + average + ".";

            

        }
    }
}
