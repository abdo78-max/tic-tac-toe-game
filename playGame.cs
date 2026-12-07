using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tic_tac_toe_game.Properties;

namespace tic_tac_toe_game
{
    public partial class playGame : Form
    {
        enum enPlayer
        {
            PLAYER1 = 1, PLAYER2 = 2
        }
        enum enWinner
        {
            TIE = 0, PLAYER1 = 1, PLAYER2 = 2
        };
        enum enXandO
        {
        	X = 1, O = 2,
        };
        struct stGameStatus
        {
            public enWinner?winner;
            public int playCount;
        }
        stGameStatus gameStatus = new stGameStatus();
        enPlayer playerturn = enPlayer.PLAYER1;
        enXandO?[ , ] xAndoGame = new enXandO?[3, 3];
        public playGame()
        {
            InitializeComponent();
        }
        private void putXandO(int row, int col, enXandO player)
        {
            if (player == enXandO.X)
            {
                xAndoGame[row, col] = enXandO.X;
            }
            else if (player == enXandO.O)
            {
                xAndoGame[row, col] = enXandO.O;
            }
        }
        private void playerTurn(string player)
        {
            lblPlayer.Text = player;
        }
        private enWinner? checkWinner()
        {
            enWinner? winner = enWinner.TIE;
            if (xAndoGame[0, 0] != null && xAndoGame[0, 0] == xAndoGame[0, 1] && xAndoGame[0, 1] == xAndoGame[0, 2])
            {
                return winner = (xAndoGame[0, 0] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[1, 0] != null && xAndoGame[1, 0] == xAndoGame[1, 1] && xAndoGame[1, 1] == xAndoGame[1, 2])
            {
                return winner = (xAndoGame[1, 0] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[2, 0] != null && xAndoGame[2, 0] == xAndoGame[2, 1] && xAndoGame[2, 1] == xAndoGame[2, 2])
            {
                return winner = (xAndoGame[2, 0] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[0, 0] != null && xAndoGame[0, 0] == xAndoGame[1, 0] && xAndoGame[1, 0] == xAndoGame[2, 0])
            {
                return winner = (xAndoGame[0, 0] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[0, 1] != null && xAndoGame[0, 1] == xAndoGame[1, 1] && xAndoGame[1, 1] == xAndoGame[2, 1])
            {
                return winner = (xAndoGame[0, 1] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[0, 2] != null && xAndoGame[0, 2] == xAndoGame[1, 2] && xAndoGame[1, 2] == xAndoGame[2, 2])
            {
                return winner = (xAndoGame[0, 2] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[0, 0] != null && xAndoGame[0, 0]==xAndoGame[1, 1] && xAndoGame[1, 1] == xAndoGame[2, 2])
            {
                return winner = (xAndoGame[0, 0] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else if (xAndoGame[0, 2] != null && xAndoGame[0, 2] == xAndoGame[1, 1] && xAndoGame[1, 1] == xAndoGame[2, 0])
            {
                return winner = (xAndoGame[0, 2] == enXandO.X) ? enWinner.PLAYER1 : enWinner.PLAYER2;
            }
            else
            {
                if(gameStatus.playCount<9)
                {
                    return null;
                }
            }
            return winner;
        }
        private void HandleCellClick(int row, int col, ref Image resource)
        {
            if (xAndoGame[row, col] == null)
            {
                if (playerturn==enPlayer.PLAYER1)
                {
                    playerturn = enPlayer.PLAYER2;
                    putXandO(row, col, enXandO.X);
                    gameStatus.playCount++;
                    resource = Properties.Resources.x1;
                    playerTurn("Player 2's turn");
                }
                else
                {
                    playerturn = enPlayer.PLAYER1;
                    putXandO(row, col, enXandO.O);
                    gameStatus.playCount++;
                    resource = Properties.Resources.O;
                    playerTurn("Player 1's turn");
                }
            }
            else
            {
                MessageBox.Show("This cell is already occupied. Please choose another cell.", "Invalid Move", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void disableControls()
        {
            pbQuestion1.Enabled = false;
            pbQuestion2.Enabled = false;
            pbQuestion3.Enabled = false;
            pbQuestion4.Enabled = false;
            pbQuestion5.Enabled = false;
            pbQuestion6.Enabled = false;
            pbQuestion7.Enabled = false;
            pbQuestion8.Enabled = false;
            pbQuestion9.Enabled = false;
        }
        private void enableControls()
        {
            pbQuestion1.Enabled = true;
            pbQuestion2.Enabled = true;
            pbQuestion3.Enabled = true;
            pbQuestion4.Enabled = true;
            pbQuestion5.Enabled = true;
            pbQuestion6.Enabled = true;
            pbQuestion7.Enabled = true;
            pbQuestion8.Enabled = true;
            pbQuestion9.Enabled = true;
        }
        private void setRestartGame()
        {
            pbQuestion1.Image = Resources.question_mark_96;
            pbQuestion2.Image = Resources.question_mark_96;
            pbQuestion3.Image = Resources.question_mark_96;
            pbQuestion4.Image = Resources.question_mark_96;
            pbQuestion5.Image = Resources.question_mark_96;
            pbQuestion6.Image = Resources.question_mark_96;
            pbQuestion7.Image = Resources.question_mark_96;
            pbQuestion8.Image = Resources.question_mark_96;
            pbQuestion9.Image = Resources.question_mark_96;
            lblPlayer.Text = "Player 1's turn";
            lblWinner.Text = "in progress";
            xAndoGame = new enXandO?[3, 3];
            playerturn = enPlayer.PLAYER1;
            gameStatus.playCount = 0;
        }
        private void endGame()
        {
            gameStatus.winner = checkWinner();
            if (gameStatus.winner != null)
            {
                lblPlayer.Text = "game over";
                if (gameStatus.winner == enWinner.PLAYER2)
                {
                    lblWinner.Text = "player 2";
                }
                else if (gameStatus.winner == enWinner.PLAYER1)
                {
                    lblWinner.Text = "player 1";
                }
                else if (gameStatus.winner == enWinner.TIE)
                {
                    lblWinner.Text = "ties";
                }
                MessageBox.Show("game over", "game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                disableControls();
            }
        }
        private void changeImage(int row,int col,ref Image sendedImage)
        {
            Image image = null;
            HandleCellClick(row, col, ref image);
            if (image != null)
            sendedImage = image;
        }
        private void pbQuestion1_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion1.Image;
            changeImage(0, 0, ref image);
            pbQuestion1.Image = image;
            endGame();
        }
        private void pbQuestion2_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion2.Image;
            changeImage(0, 1, ref image);
            pbQuestion2.Image = image;
            endGame();
        }
        private void pbQuestion3_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion3.Image;
            changeImage(0, 2, ref image);
            pbQuestion3.Image = image;
            endGame();
        }
        private void pbQuestion4_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion4.Image;
            changeImage(1, 0, ref image);
            pbQuestion4.Image = image;
            endGame();
        }
        private void pbQuestion5_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion5.Image;
            changeImage(1, 1, ref image);
            pbQuestion5.Image = image;
            endGame();
        }
        private void pbQuestion6_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion6.Image;
            changeImage(1, 2, ref image);
            pbQuestion6.Image = image;
            endGame();
        }
        private void pbQuestion7_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion7.Image;
            changeImage(2, 0, ref image);
            pbQuestion7.Image = image;
            endGame();
        }
        private void pbQuestion8_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion8.Image;
            changeImage(2, 1, ref image);
            pbQuestion8.Image = image;
            endGame();
        }
        private void pbQuestion9_Click(object sender, EventArgs e)
        {
            Image image = pbQuestion9.Image;
            changeImage(2, 2, ref image);
            pbQuestion9.Image = image;
            endGame();
        }
        private void btnRestartGame_Click(object sender, EventArgs e)
        {
            enableControls();
            setRestartGame();
        }
    }
}
