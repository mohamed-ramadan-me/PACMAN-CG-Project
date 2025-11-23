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
using NAudio.Wave;
using System.Diagnostics.CodeAnalysis;

namespace CG_Project
{
    public partial class Form2 : Form
    {
        bool goUp, goDown, goLeft, goRight;

        int score, playerSpeed, redghostSpeed, redghostSpeed2, yellowghostSpeed, yellowghostSpeed2, pinkghostSpeed, pinkghostSpeed2;

        private SoundPlayer soundplayer;
        private SoundPlayer soundplayer2;
        private SoundPlayer soundplayer3;

        private WaveOutEvent soundplayer4;
        private AudioFileReader soundreader4;

        private bool isplaying = true;
        Bitmap b = new Bitmap(276, 231);

        public Form2()
        {
            InitializeComponent();
            this.FormClosed += new FormClosedEventHandler(Form2_FormClosed);
            reset_game();
            KeyPreview = true;
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();  // Ensure the application exits when Form2 is closed
        }

        public void Form2_Load(object sender, EventArgs e)
        {
            soundplayer = new SoundPlayer("Pac-man theme remix - By Arsenic1987.wav");
            soundplayer2 = new SoundPlayer("Pac-Man Death - Sound Effect (HD).wav");
            soundplayer3 = new SoundPlayer("pacman victory.wav");

            soundreader4 = new AudioFileReader("Waka.wav");
            soundplayer4 = new WaveOutEvent();
            soundplayer4.Init(soundreader4);

            soundplayer.PlayLooping();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void gost_Click(object sender, EventArgs e)
        {

        }

        private void keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) { goUp = true; }
            if (e.KeyCode == Keys.S) { goDown = true; }
            if (e.KeyCode == Keys.A) { goLeft = true; }
            if (e.KeyCode == Keys.D) { goRight = true; }
        }
        
        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W) { goUp = false; }
            if (e.KeyCode == Keys.S) { goDown = false; }
            if (e.KeyCode == Keys.A) { goLeft = false; }
            if (e.KeyCode == Keys.D) { goRight = false; }
        }

        taboot taboot1 = new taboot();

        private void main_game_timer(object sender, EventArgs e)
        {

            textscore.Text = "Score: " + score;
            Point previousLocation = pacman.Location; // Save current location before movement

            if (goLeft == true)
            {
                pacman.Left -= playerSpeed;
                pacman.Image = Properties.Resources.ZF6W;
            }
            if (goRight == true)
            {
                pacman.Left += playerSpeed;
                pacman.Image = Properties.Resources.ZF6W_reversed;
            }
            if (goDown == true)
            {
                pacman.Top += playerSpeed;
                pacman.Image = Properties.Resources.ZF6W_down;
            }
            if (goUp == true)
            {
                pacman.Top -= playerSpeed;
                pacman.Image = Properties.Resources.ZF6W_up;
            }

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox)
                {

                    if ((string)x.Tag == "coin" && x.Visible == true)
                    {
                        if (pacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            score += 1;
                            x.Visible = false;
                            PlayWakaSound();
                        }
                    }

                    if ((string)x.Tag == "wall")
                    {
                        if (pacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            pacman.Location = previousLocation;
                        }
                    }

                    if ((string)x.Tag == "ghost")
                    {
                        if (pacman.Bounds.IntersectsWith(x.Bounds))
                        {
                            gameLost("خد تابوتك معاك وانت ماشي يصحبي");
                            button3.Text = "جرب مرة كمان؟";
                            button3.Visible = true;
                            if (isplaying == true)
                            {
                                soundplayer.Stop();
                                isplaying = false;
                            }
                            pacman.Image = Properties.Resources._12CF;
                            soundplayer2.Play();
                            pictureBox105.Visible = true;
                            timer1.Start();
                            button5.Visible = true;
                        }
                    }

                    if (x.Name == "red_ghost_2")
                    {
                        red_ghost_2.Left += redghostSpeed2;
                        if (red_ghost_2.Bounds.IntersectsWith(pictureBox44.Bounds) || red_ghost_2.Bounds.IntersectsWith(pictureBox46.Bounds))
                        {
                            redghostSpeed2 = -redghostSpeed2;
                        }
                    }

                    if (x.Name == "red_ghost")
                    {
                        red_ghost.Left += redghostSpeed;
                        if (red_ghost.Bounds.IntersectsWith(pictureBox70.Bounds) || red_ghost.Bounds.IntersectsWith(pictureBox71.Bounds))
                        {
                            redghostSpeed = -redghostSpeed;
                        }
                    }

                    if (x.Name == "yellow_ghost_2")
                    {
                        yellow_ghost_2.Left -= yellowghostSpeed2;
                        if (yellow_ghost_2.Bounds.IntersectsWith(pictureBox46.Bounds) || yellow_ghost_2.Bounds.IntersectsWith(pictureBox53.Bounds))
                        {
                            yellowghostSpeed2 = -yellowghostSpeed2;
                        }
                    }

                    if (x.Name == "yellow_ghost")
                    {
                        yellow_ghost.Left -= yellowghostSpeed;
                        if (yellow_ghost.Bounds.IntersectsWith(pictureBox62.Bounds) || yellow_ghost.Bounds.IntersectsWith(pictureBox68.Bounds))
                        {
                            yellowghostSpeed = -yellowghostSpeed;
                        }
                    }

                    if (x.Name == "pink_ghost")
                    {
                        pink_ghost.Top -= pinkghostSpeed;
                        if (pink_ghost.Bounds.IntersectsWith(pictureBox25.Bounds) || pink_ghost.Bounds.IntersectsWith(pictureBox36.Bounds))
                        {
                            pinkghostSpeed = -pinkghostSpeed;
                        }
                    }

                    if (x.Name == "pink_ghost_2")
                    {
                        pink_ghost_2.Top -= pinkghostSpeed2;
                        if (pink_ghost_2.Bounds.IntersectsWith(pictureBox24.Bounds) || pink_ghost_2.Bounds.IntersectsWith(pictureBox35.Bounds))
                        {
                            pinkghostSpeed2 = -pinkghostSpeed2;
                        }
                    }
                }
            }

            if (score == 30)
            {
                gameWon("عاش يا بطل");
                button3.Text = "!البحر يحب الزيادة";
                button3.Visible = true;
                if (isplaying == true)
                {
                    soundplayer.Stop();
                    isplaying = false;
                }
                soundplayer3.Play();
            }
        }

        private void reset_game()
        {
            isplaying = true;

            pacman.Image = Properties.Resources.ZF6W_reversed;

            textscore.Text = "Score: 0";
            score = 0;
            redghostSpeed = 5;
            redghostSpeed2 = 5;
            yellowghostSpeed = 5;
            yellowghostSpeed2 = 5;
            pinkghostSpeed = 5;
            pinkghostSpeed2 = 5;
            playerSpeed = 8;

            pacman.Left = 373;
            pacman.Top = 53;

            red_ghost.Left = 581;
            red_ghost.Top = 863;

            red_ghost_2.Left = 770;
            red_ghost_2.Top = 53;

            yellow_ghost.Left = 1198;
            yellow_ghost.Top = 564;

            yellow_ghost_2.Left = 1697;
            yellow_ghost_2.Top = 53;

            pink_ghost.Left = 1666;
            pink_ghost.Top = 649;

            pink_ghost_2.Left = 1389;
            pink_ghost_2.Top = 850;

            button3.Visible = false;
            button4.Text = "ايقاف الموسيقي";
            button5.Text = "وقف لف التابوت";
            button5.Visible = false;
            //pictureBox105.Visible = false;
            timer1.Stop();

            foreach (Control x in this.Controls)
            {
                if (x is PictureBox)
                {
                    x.Visible = true;
                }
            }

            game_timer.Start();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void gameWon(string message)
        {
            game_timer.Stop();

            textscore.Text = "Score: " + score + Environment.NewLine + message;
        }

        private void gameLost(string message)
        {
            game_timer.Stop();

            textscore.Text = "Score: " + score + Environment.NewLine + message;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            reset_game();
            soundplayer.PlayLooping();
            pictureBox105.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (isplaying == true)
            {
                soundplayer.Stop();
                button4.Text = "تشغيل الموسيقي";
                isplaying = false;
            }
            else if (isplaying == false)
            {
                soundplayer.PlayLooping();
                button4.Text = "ايقاف الموسيقي";
                isplaying = true;
            }
        }

        private void PlayWakaSound()
        {
            soundreader4.Position = 0; // Reset to start
            soundplayer4.Play();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                button5.Text = "لف التابوت";
            }
            else
            {
                timer1.Start();
                button5.Text = "وقف لف التابوت";
            }
        }

        private void Render()
        {
            taboot1.Draw(b, 138, 115);
            pictureBox105.Image = b;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            taboot1.RotationAngle += 1; // Increment rotation angle
            Render();
        }
    }
}