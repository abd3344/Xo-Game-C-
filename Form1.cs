using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tic_Tac_Toe_Game.Properties;

namespace Tic_Tac_Toe_Game
{
    public partial class TicTacToeGamee : Form
    {
        public TicTacToeGamee()
        {
            InitializeComponent();
        }
        int counter=0;
        private void TheGameFinshe()
        {

            MessageBox.Show("GameOver ", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
        
            InProgress.Text = Player.Text;
            Player.Text = "GameOver";
            pictureBox9.Enabled = pictureBox8.Enabled = pictureBox7.Enabled = 
                pictureBox6.Enabled = pictureBox5.Enabled = pictureBox4.Enabled = 
                pictureBox3.Enabled = pictureBox2.Enabled = pictureBox1.Enabled = false;

        }
        void ChangeColor(PictureBox p1, PictureBox p2, PictureBox p3)
        {
            p1.BackColor = p2.BackColor = p3.BackColor = Color.Green;
        }
        private  bool ChecakWhoTheWin(PictureBox p1,PictureBox p2, PictureBox p3 )
        {
            if (p1.Tag == p2.Tag && p1.Tag == p3.Tag)
            {
                ChangeColor(p1, p2, p3);
                return true;
            } else
                return false;
                    

        }
      
        private void WhoWin()
        {

            if (ChecakWhoTheWin(pictureBox1,pictureBox2,pictureBox3)) {

            
                TheGameFinshe();
            }

                else if (ChecakWhoTheWin(pictureBox1, pictureBox5, pictureBox8)) {
               
                TheGameFinshe();
            }
               else if(ChecakWhoTheWin(pictureBox2, pictureBox4, pictureBox6)) {
                
                TheGameFinshe();
            }
            else if  (ChecakWhoTheWin(pictureBox3, pictureBox7, pictureBox9)) {
              
                TheGameFinshe();
            }


            else if(ChecakWhoTheWin(pictureBox5, pictureBox7, pictureBox4)) {
               
                TheGameFinshe();
            }

             else if (ChecakWhoTheWin(pictureBox8, pictureBox6, pictureBox9)) {
               
                TheGameFinshe();
            }

            else if (ChecakWhoTheWin(pictureBox1, pictureBox4, pictureBox9)) {
              
                TheGameFinshe();
            }
            else if(ChecakWhoTheWin(pictureBox3, pictureBox4, pictureBox8)) {
                
                TheGameFinshe();
            }
            else if (counter == 9)
            {
                InProgress.Text = "Draw";

                MessageBox.Show("GameOver ", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Player.Text = "GameOver";
            }
        }
        private void TicTacToeGamee_Load(object sender, EventArgs e)
        {
        }

        private void TicTacToeGamee_Paint(object sender, PaintEventArgs e)
        {

            Pen pen = new Pen(Color.White, 15);
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(pen, 400, 300, 1050, 300);
            e.Graphics.DrawLine(pen, 400, 460, 1050, 460);
            e.Graphics.DrawLine(pen, 610, 140, 610, 620);
            e.Graphics.DrawLine(pen, 840, 140, 840, 620);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
          
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox1.Image = Resources.X;
                pictureBox1.Tag = "X";
                WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";
               
            }
            else
            {
                pictureBox1.Image = Resources.O;
                pictureBox1.Tag = "O";
                WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";
         
            }
         
          
            pictureBox1.Enabled = false;
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox2.Image = Resources.X;
                pictureBox2.Tag = "X";
                WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else
            {
                pictureBox2.Image = Resources.O;
                pictureBox2.Tag = "O";
                WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
           

            pictureBox2.Enabled = false;
        }

        private void pictureBox3_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox3.Image = Resources.X;
                pictureBox3.Tag = "X";
                WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else {
                pictureBox3.Image = Resources.O;
                pictureBox3.Tag = "O";
                WhoWin();
              
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }

           
           
            pictureBox3.Enabled = false;
        }

        private void pictureBox5_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox5.Image = Resources.X;
                pictureBox5.Tag = "X";
                WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else { 
        pictureBox5.Image = Resources.O;
                pictureBox5.Tag = "O";
                WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";


            }
           
          
            pictureBox5.Enabled = false;
        }

        private void pictureBox7_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox7.Image = Resources.X;
                pictureBox7.Tag = "X";
                WhoWin();

                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else { 
                pictureBox7.Image = Resources.O; pictureBox7.Tag = "O"; WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
          
          
            pictureBox7.Enabled = false;
        }

        private void pictureBox4_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox4.Image = Resources.X;
                pictureBox4.Tag = "X";
                WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else { 
            pictureBox4.Image = Resources.O; pictureBox4.Tag = "O"; WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
            
          
            pictureBox4.Enabled = false;
        }

        private void pictureBox8_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox8.Image = Resources.X; pictureBox8.Tag = "X"; WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else { 
            pictureBox8.Image = Resources.O; pictureBox8.Tag = "O"; WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
           
           
            pictureBox8.Enabled = false;
        }

        private void pictureBox6_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox6.Image = Resources.X; pictureBox6.Tag = "X"; WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";

            }
            else
            {
                pictureBox6.Image = Resources.O; pictureBox6.Tag = "O"; WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
          
          
            pictureBox6.Enabled = false;
        }

        private void pictureBox9_MouseDown(object sender, MouseEventArgs e)
        {
            counter++;
            if (Player.Text == "Player1")
            {
                pictureBox9.Image = Resources.X; pictureBox9.Tag = "X"; WhoWin();
                if (Player.Text == "Player1")
                    Player.Text = "Player2";


            }
            else
            {
                pictureBox9.Image = Resources.O; pictureBox9.Tag = "O"; WhoWin();
                if (Player.Text == "Player2")
                    Player.Text = "Player1";

            }
            
               pictureBox9.Enabled = false;

        }

       
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Player_Click(object sender, EventArgs e)
        {

        }

        private void RestartGame_Click(object sender, EventArgs e)
        {
            pictureBox9.Image = pictureBox8.Image = pictureBox7.Image = pictureBox6.Image = pictureBox5.Image = pictureBox4.Image = pictureBox3.Image = pictureBox2.Image = pictureBox1.Image = Resources.question_mark_96;
            pictureBox9.BackColor = pictureBox8.BackColor = pictureBox7.BackColor = pictureBox6.BackColor = pictureBox5.BackColor = pictureBox4.BackColor = pictureBox3.BackColor = pictureBox2.BackColor = pictureBox1.BackColor = Color.Black;
            pictureBox9.Tag = 9; pictureBox8.Tag =8; pictureBox7.Tag =7; pictureBox6.Tag = 6; pictureBox5.Tag =5; pictureBox4.Tag = 4; pictureBox3.Tag = 3; pictureBox2.Tag =2; pictureBox1.Tag = 1;
            counter = 0;
            pictureBox9.Enabled = pictureBox8.Enabled = pictureBox7.Enabled = pictureBox6.Enabled = pictureBox5.Enabled = pictureBox4.Enabled = pictureBox3.Enabled = pictureBox2.Enabled = pictureBox1.Enabled = true;
            Player.Text = "Player1";
            InProgress.Text = "In Progress";
        }
    }
}
