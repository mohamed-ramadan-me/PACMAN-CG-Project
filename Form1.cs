using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace CG_Project
{
    public partial class Form1 : Form
    {
        // Variables for playing/stopping sound
        private SoundPlayer soundplayer;
        private bool isplaying = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            soundplayer = new SoundPlayer("Pacman.wav");
            soundplayer.PlayLooping();
        }

        // Play/Stop Sound button
        private void button3_Click(object sender, EventArgs e)
        {
            // checks if the sound is playing or not
            if (isplaying == true)
            {
                soundplayer.Stop();
                button3.Text = "تشغيل الموسيقي";
                isplaying = false;
            }
            else if (isplaying == false)
            {
                soundplayer.PlayLooping();
                button3.Text = "ايقاف الموسيقي";
                isplaying = true;
            }
        }

        // Button to Exit the App
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            soundplayer.Stop();
            button3.Text = "تشغيل الموسيقي";
            isplaying = false;

            Form2 f2 = new Form2();
            f2.Show();

            this.Hide();
        }

    }
}
