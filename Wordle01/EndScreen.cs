using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wordle01
{
    public partial class EndScreen : Form
    {
        Label[] labels;
        public EndScreen()
        {
            InitializeComponent();
            labels = new Label[] { label17, label18, label20, label19, label22, label21 };  //  Guess Distribution Labels
        }

        public void Stats(int gamesPlayed, int wins, int currentStreak, int maxStreak, int[] winGuesses)
        {
            double winPercentage = Math.Round((double)wins / gamesPlayed * 100);
            label5.Text = gamesPlayed.ToString();
            label6.Text = winPercentage.ToString() + "%";
            label7.Text = currentStreak.ToString();
            label8.Text = maxStreak.ToString();
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].Text = winGuesses[i].ToString();
                if (winGuesses[i] > 0)
                {
                    labels[i].BackColor = Color.LimeGreen;
                    labels[i].ForeColor = Color.White;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)  //  New Game Button
        {
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)  //  Close Button
        {
            Application.Exit();
        }
    }
}
