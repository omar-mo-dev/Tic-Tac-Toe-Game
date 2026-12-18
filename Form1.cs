using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO_Game.Properties;

namespace XO_Game
{
    public partial class TicTacToeGame : Form
    {
        public TicTacToeGame()
        {
            InitializeComponent();
        }


        private void ShowMainMenu()
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            lblTurn.Visible = false;
            lblWinner.Visible = false;
            btnReset.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
            button6.Visible = false;
            button7.Visible = false;
            button8.Visible = false;
            button9.Visible = false;
            btnExit.Visible = false;
            IsGameStart = false;
            this.Invalidate();

            btnSingle.Visible = true;
            btnPlayers.Visible = true;
            btnQuit.Visible = true;

            lbTic.Visible = true;
            lbTac.Visible = true;
            lbToe.Visible = true;

        }


        private void StartGame(Button button)
        {
            if (button.Tag.ToString() == "Single")
                GameMode = enGameMode.SinglePlayer;
            else
                GameMode = enGameMode.TwoPlayers;

           
            IsGameStart = true;
            btnPlayers.Visible = false;
            btnSingle.ForeColor = Color.White;
            btnSingle.Visible = false;
            
            btnQuit.Visible = false;
            lbTic.Visible = false;
            lbTac.Visible = false;
            lbToe.Visible = false;
            ResetGame();
            this.Invalidate(true);
            this.Update();

        }



        private bool IsGameStart = false;
        stGameStatus GameStatus;
        enGameMode GameMode;
        


        enum enPlayer
        {
            Player, Player2, Computer 
        }

        enum enWinner
        {
            Player, Player2, Computer, Draw, InProgress
        }

       enum enGameMode
        {
            SinglePlayer, TwoPlayers
        }

        struct stGameStatus
        {
            public enPlayer PlayerTurn;
            public enWinner Winner;
            public byte PlayCount;
        }


        private void Paint_Form(object sender, PaintEventArgs e)
        {
            if (IsGameStart)
            {
                Color White = Color.FromArgb(255, 255, 255, 255);
                Pen WhitePen = new Pen(White);
                WhitePen.Width = 15;

                WhitePen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                WhitePen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                e.Graphics.DrawLine(WhitePen, 650, 150, 650, 520);
                e.Graphics.DrawLine(WhitePen, 450, 150, 450, 520);
                e.Graphics.DrawLine(WhitePen, 300, 270, 800, 270);
                e.Graphics.DrawLine(WhitePen, 300, 400, 800, 400);


            }
        }


        private void ResetButton(Button button)
        {
            button.Visible = true;
            button.Image = Resources.question_mark;
            button.BackColor = Color.Transparent;
            button.Tag = "?";
        }
        private void ResetGame()
        {
            ResetButton(button1);
            ResetButton(button2);
            ResetButton(button3);
            ResetButton(button4);
            ResetButton(button5);
            ResetButton(button6);
            ResetButton(button7);
            ResetButton(button8);
            ResetButton(button9);
            btnExit.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            lblTurn.Visible = true;
            lblWinner.Visible = true;
            btnReset.Visible = true;

            GameStatus.PlayerTurn = enPlayer.Player;
            GameStatus.Winner = enWinner.InProgress;
            GameStatus.PlayCount = 0;
            if (GameMode == enGameMode.SinglePlayer)
                lblTurn.Text = "Player";
            else
                lblTurn.Text = "Player 1";
            lblWinner.Text = "In Progress";
        }

        private bool CheckValues(Button button1, Button button2, Button button3)
        {
            if(button1.Tag.ToString() != "?"
                && button1.Tag.ToString() == button2.Tag.ToString()
                && button1.Tag.ToString() == button3.Tag.ToString())
            {
                button1.BackColor = Color.YellowGreen;
                button2.BackColor = Color.YellowGreen;
                button3.BackColor = Color.YellowGreen;
                if(button1.Tag.ToString() == "X")
                {
                    GameStatus.Winner = enWinner.Player;
                }
                else
                {
                    if (GameMode == enGameMode.SinglePlayer)
                        GameStatus.Winner = enWinner.Computer;
                    else
                        GameStatus.Winner = enWinner.Player2;
                }
                    EndGame();
                return true;
            }
            return false;
        }

        private void EndGame()
        {
            switch(GameStatus.Winner)
            {
                case enWinner.Player:
                    if (GameMode == enGameMode.SinglePlayer)
                        lblWinner.Text = "Player";
                    else
                        lblWinner.Text = "Player 1";
                        break;

                    case enWinner.Computer:
                    lblWinner.Text = "Computer";
                    break;


                case enWinner.Player2:
                    lblWinner.Text = "Player 2";
                    break;

                default:
                    lblWinner.Text = "Draw";
                    break;
            }

            lblTurn.Text = "Game Over";

            MessageBox.Show(lblWinner.Text, "Winner", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

       
        }

        private void CheckWinningLine()
        {
            if(CheckValues(button1, button2, button3))
                    return;
            if (CheckValues(button1, button4, button7))
                return;
            if (CheckValues(button1, button5, button9))
                return;
            if (CheckValues(button4, button5, button6))
                return;
            if (CheckValues(button7, button8, button9))
                return;
            if (CheckValues(button2, button5, button8))
                return;
            if (CheckValues(button3, button6, button9))
                return;
            if (CheckValues(button3, button5, button7))
                return;
        }


        private bool IsValidMove(Button button)
        {
            return button.Tag.ToString() == "?";
        }

        private void PlayPlayerTurn(Button button)
        {
            if (!IsValidMove(button))
            {
                MessageBox.Show("Wrong Choice", "Error", MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
            }

            else
            {
                if(GameStatus.PlayerTurn == enPlayer.Player)
                {
                    button.Image = Resources.X;
                    button.Tag = "X";
                    switch(GameMode)
                    {
                        case enGameMode.SinglePlayer:
                            GameStatus.PlayerTurn = enPlayer.Computer;
                            break;

                        case enGameMode.TwoPlayers:
                            GameStatus.PlayerTurn = enPlayer.Player2;
                            lblTurn.Text = "Player 2";
                            break;

                    }
                }

                else
                {
                    if (GameStatus.PlayerTurn == enPlayer.Player2)
                    {
                        button.Image = Resources.O;
                        button.Tag = "O";
                        GameStatus.PlayerTurn = enPlayer.Player;
                        lblTurn.Text = "Player 1";
                    }
                }

                GameStatus.PlayCount++;
                CheckWinningLine();
            }
        }

        private bool GetRandomAvailableButton(ref Button button)
        {
            Random rand = new Random();
            byte Choice;
            bool InvalidChoice = true;

            if (GameStatus.PlayCount == 9)
                return false;

            while (InvalidChoice)
            {
                Choice = Convert.ToByte(rand.Next(1, 10));
                switch(Choice)
                {
                    case 1:
                        button = button1;
                        break;

                        case 2:
                        button = button2;
                        break;

                        case 3:
                        button = button3;
                        break; 
                    case 4:
                        button = button4;
                        break;
                        case 5:
                        button = button5;
                        break;
                        case 6:
                        button = button6;
                        break;
                        case 7:
                        button = button7;
                        break;
                        case 8:
                        button = button8;
                        break;
                    case 9:
                        button = button9;
                        break;

                }

                if (button.Tag.ToString() == "?")
                {
                    InvalidChoice = false;
                    return true;
                }

            }
            return false;
        }

        private void CheckDraw()
        {
            if (GameStatus.PlayCount == 9
                && GameStatus.Winner == enWinner.InProgress)
            {
                GameStatus.Winner = enWinner.Draw;
                EndGame();
                return;
            }
        }

        private void PlayComputerTurn(Button button)
        {

            if (GameStatus.PlayerTurn == enPlayer.Computer
                 && GameStatus.Winner == enWinner.InProgress)
            {

                if(GetRandomAvailableButton(ref button))
                {
                    button.Image = Resources.O;
                    button.Tag = "O";
                    GameStatus.PlayerTurn = enPlayer.Player;
                    GameStatus.PlayCount++;
                    CheckWinningLine();
                }
            }
        }

        private void ProcessPlayerMove(Button button)
        {
            if (GameStatus.Winner == enWinner.InProgress)
            {
                PlayPlayerTurn(button);
                CheckDraw();
                PlayComputerTurn(button);
                
            }



        }





        private void button_Click(object sender, EventArgs e)
        {
            ProcessPlayerMove((Button)sender);
        }

       
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowMainMenu();
        }

        private void btnSingle_Click(object sender, EventArgs e)
        {
            StartGame((Button)sender);
        }

        private void btnPlayers_Click(object sender, EventArgs e)
        {
            StartGame((Button)sender);
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to quit the game?", "Confirm Quit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Return to Main Menu?","Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question
                ,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ShowMainMenu();
            }
        }

     
    }
}
