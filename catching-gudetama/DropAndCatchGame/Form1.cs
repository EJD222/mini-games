using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DropAndCatchGame
{

    public partial class DropAndCatchMainGame : Form
    {
        
        bool goingLeft, goingRight;
        int speed = 4;
        int score = 0;
        int missed = 0;

        Random randomX = new Random(); //Random Generator for X Value
        Random randomY = new Random(); //Random Generator for Y Value

        PictureBox missedItem = new PictureBox(); //Container if the Player did not Catch the Item

        public DropAndCatchMainGame()
        {
            InitializeComponent();
            GameTimer.Stop();
            MainGame();
        }

        private void MainGameTimerEvent(object sender, EventArgs e)
        {
            txtScore.Text = "" + score;
            txtMiss.Text = "" + missed;

            PlayerMovement();
            ItemsFallingAndCatching();
            GameLevels();
            LoseGame();
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left)
            {
                goingLeft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goingRight = true;
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left)
            {
                goingLeft = false;
            }
            if(e.KeyCode == Keys.Right)
            {
                goingRight = false;
            }

        }

        private void DropAndCatch_Load(object sender, EventArgs e)
        {
            DoubleBuffered = true;
        }

        private void MainGame()
        {
            foreach(Control x in this.Controls)
            {
                if(x is PictureBox && (string)x.Tag == "ItemsToCatch") //Random Position of the Falling Items, if x is a type of
                                                                     //picture box AND it has the tag of the Falling Items
                {
                    x.Top = randomY.Next(80, 300) * -1; //randomY.Next(80, 100) - It generates a Positive Number, then *-1 so
                                                        //that the Falling Items will start out of the Frame
                                                        //Then the Timer will bring them down towards the player

                    x.Left = randomX.Next(5, this.ClientSize.Width - x.Width); //Border 5 on Left, Border Right - Width of Form minus Width of 1 Falling Item
                }
            }
            
            Player.Left = this.ClientSize.Width / 2; //Position Player in Center
            Player.Image = Properties.Resources.StandardPan; //Set this Image when the Player is going Right

            goingLeft = false;
            goingRight = false;
            speed = 4;
            score = 0;
            missed = 0;
            

            if (MessageBox.Show("Don't let Gudetama Fall! \nCatch Gudetama using the Pan.","Start!", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
            {
                GameTimer.Start();
            }
          
        }

        private void PlayerMovement()
        {
            if(goingLeft == true && Player.Left > 0)
            {
                Player.Left -= 12; //Move the Player 12 pixels to the Left
                Player.Image = Properties.Resources.LeftPan;
            }

            if(goingRight == true && Player.Left + Player.Width < this.ClientSize.Width) //if the goingRight is true AND players' width and left is less than
                                                                                         //form width meaning the player is still within the frame of the game
            {
                Player.Left += 12;
                Player.Image = Properties.Resources.StandardPan; //Move the Player 12 pixels to the Right
            }
        }

        private void ItemsFallingAndCatching()
        {
            foreach(Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag=="ItemsToCatch")
                {
                    x.Top += speed;

                    if(x.Top + x.Height > this.ClientSize.Height)
                    {
                        missedItem.Image = Properties.Resources.BrokenGudetama;
                        missedItem.Location = x.Location;
                        missedItem.Width = 105;
                        missedItem.Height = 60;
                        missedItem.BackColor = Color.Transparent;

                        this.Controls.Add(missedItem);
                        x.Top = randomY.Next(80, 300) *-1;
                        x.Left = randomX.Next(5, this.ClientSize.Width - x.Width);
                        missed += 1;
                        Player.Image= Properties.Resources.CrackedPan;
                    }

                    if (Player.Bounds.IntersectsWith(x.Bounds))
                    {
                        x.Top = randomY.Next(80, 300) * -1;
                        x.Left = randomX.Next(5, this.ClientSize.Width - x.Width);
                        score += 1;
                    }
                }
            }
        }

        private void GameLevels()
        {
            if (score >= 20)
            {
                speed = 6;
            }

            if (score >= 40)
            {
                speed = 8;
            }

            if (score >= 60)
            {
                speed = 10;
            }

            if (score >= 80)
            {
                speed = 12;
            }
        }

        private void LoseGame()
        {
            if(missed == 5)
            {
                GameTimer.Stop();
                if (MessageBox.Show("Do you Want to Play Again?", "You Lost!", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    MainGame();
                }
                else 
                {
                    Environment.Exit(0);
                }
            }
        }


    }
}
