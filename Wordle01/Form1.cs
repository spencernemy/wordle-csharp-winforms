using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.CompilerServices;

namespace Wordle01
{
    public partial class Form1 : Form
    {
        // Stats Screen Vars
        int gamesPlayed = 0;  // number of games played, used for stats screen
        int wins = 0;
        int currentStreak = 0;
        int maxStreak = 0;
        int[] winGuesses = { 0, 0, 0, 0, 0, 0 };

        // Game Vars
        int guess = 0;  // determines which guess (out of 6, zero based) the user is currently on
        int letter = 0; // determines which letter the user is currently on
        char[] letters = { ' ', ' ', ' ', ' ', ' ' };  // populates with user input guess letters
        Button[] currentGuessKeys = new Button[5];  //  populates with user input guess button objects
        TextBox[,] textBoxes;  //  array of all textboxes used for words
        Button[] keyboard;  //  array of all keyboard buttons
        string[] wordList;  // array of all possible GAME SOLUTIONS from text file
        string[] dictionaryList; // array of all possible INPUTS from text file
        int word = 0; // determines which index of wordList will be played
        Random random = new Random();
        EndScreen end = new EndScreen();
        public Form1()
        {
            InitializeComponent();
            textBoxes = new TextBox[,] { { textBox1, textBox2, textBox3, textBox4, textBox5 },      // creates 2D array of all textboxes for iteration
                                         { textBox10, textBox9, textBox8, textBox7, textBox6 },
                                         { textBox15, textBox14, textBox13, textBox12, textBox11 },
                                         { textBox20, textBox19, textBox18, textBox17, textBox16 },
                                         { textBox25, textBox24, textBox23, textBox22, textBox21 },
                                         { textBox30, textBox29, textBox28, textBox27, textBox26 }};
            keyboard = new Button[] { button1, button2, button3, button4, button5, button6, button7, button8, button9, button10,
                                      button11, button12, button13, button14, button15, button16, button17, button18, button19,
                                      button20, button21, button22, button23, button24, button25, button27 };
            wordList = File.ReadAllLines("wordlist.txt"); // adds list of words to array
            dictionaryList = File.ReadAllLines("dictionarylist.txt");
            dictionaryList = Array.ConvertAll(dictionaryList, d => d.ToUpper());
            ResetGame();
        }

        private void CheckGuess()
        {
            string s = new string(letters);
            if (!s.Contains(" "))
            {
                char[] temp = wordList[word].ToCharArray();
                // ----- Colors -----
                for (int i = 0; i < 5; i++) // for each letter in guess
                {
                    if (letters[i] == wordList[word][i])  // turns green if letter is correct
                    {
                        textBoxes[guess, i].ForeColor = Color.White;
                        textBoxes[guess, i].BackColor = Color.LimeGreen;
                        currentGuessKeys[i].BackColor = Color.LimeGreen;
                        currentGuessKeys[i].ForeColor = Color.White;
                        temp[i] = ' ';
                        letters[i] = ' ';
                    }
                } 
                for (int i = 0; i < 5; i++)  // turns orange if letter exists in string but wrong position
                {
                    if (!(textBoxes[guess, i].BackColor == Color.LimeGreen) && !(temp[i] == ' '))
                    {
                        for (int j = 0; j < 5; j++)
                        {
                            if (temp[i] == letters[j] && !(temp[i] == ' '))
                            {
                                temp[i] = ' ';
                                letters[j] = ' ';
                                textBoxes[guess, j].BackColor = Color.Orange;
                                textBoxes[guess, j].ForeColor = Color.White;
                                if (!(currentGuessKeys[j].BackColor == Color.LimeGreen))
                                {
                                    currentGuessKeys[j].BackColor = Color.Orange;
                                    currentGuessKeys[j].ForeColor = Color.White;
                                }
                                break;
                            }
                        }
                    }
                }
                for (int i = 0; i < 5; i++)
                {
                    if (!(textBoxes[guess, i].BackColor == Color.LimeGreen) && !(textBoxes[guess, i].BackColor == Color.Orange))
                    {
                        textBoxes[guess, i].BackColor = Color.Gray;
                        if (!(currentGuessKeys[i].BackColor == Color.LimeGreen) && !(currentGuessKeys[i].BackColor == Color.Orange))
                        {
                            currentGuessKeys[i].BackColor = Color.Gray;
                            currentGuessKeys[i].ForeColor = Color.Black;
                        }
                    }
                }

                // ----- Conditions -----
                if (wordList[word] == s)  // if current word = guess
                {
                    MessageBox.Show("You Win!");
                    gamesPlayed++;
                    wins++;
                    currentStreak++;
                    winGuesses[guess]++;
                    UpdateMaxStreak();
                    DisplayEndScreen();
                    ResetGame(true);
                }
                else
                {
                    guess++;
                    letter = 0;
                    for (int i = 0; i < 5; i++)  // resets input letters for next guess
                    {
                        letters[i] = ' ';
                    }
                    if (guess > 5)
                    {
                        MessageBox.Show("You Lose! The word was: " + wordList[word]);
                        gamesPlayed++;
                        UpdateMaxStreak();
                        currentStreak = 0;
                        DisplayEndScreen();
                        ResetGame(true);
                    }
                }
            }
            else
            {
                MessageBox.Show("Word must be 5 letters long!");
            }
        }

        public void ResetGame(bool countGame = false)
        {
            guess = 0;
            letter = 0;
            word = random.Next(0, wordList.Length);
            //MessageBox.Show(wordList[word]);
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    textBoxes[i, j].BackColor = Color.White;
                    textBoxes[i, j].ForeColor = Color.Black;
                }
            }
            for (int i = 0; i < keyboard.Length; i++)
            {
                keyboard[i].BackColor = Color.White;
                keyboard[i].ForeColor = Color.Black;
            }
            for (int i = 0; i < letters.Length; i++) // resets current guess char array
            {
                letters[i] = ' ';
            }
            for (int i = 0; i < 6; i++)  // resets textboxes
            {
                for (int j = 0; j < 5; j++)
                {
                    textBoxes[i, j].Text = " ";
                }
            }
        }
        private void keyboard_Click(object sender, EventArgs e)  // keyboard buttons
        {
            Button button = (Button)sender;
            if (!(letter > 4))  // ensures letters typed will not go past the 5th letter
            {
                currentGuessKeys[letter] = button;           
                textBoxes[guess, letter].Text = button.Text;
                letters[letter] = Char.Parse(button.Text);  
                letter++;                                   
            }
        }
        private void backspace_Click(object sender, EventArgs e)  // backspace button
        {
            if (!(letter < 1))
            {
                letter--;
                currentGuessKeys[letter] = null;
                textBoxes[guess, letter].Text = " ";
                letters[letter] = ' ';
            }
        }
        private void button28_Click(object sender, EventArgs e)  // enter button
        {
            string s = new string(letters);
            if(!s.Contains(" "))
            {
                if (wordList.Contains(s) || dictionaryList.Contains(s)) { CheckGuess(); }
                else { MessageBox.Show("Not in word list."); }
            }
            else
            {
                MessageBox.Show("Word must be 5 letters long!");
            }
        }
        private void Reset_Click(object sender, EventArgs e) // reset game button
        {
            DialogResult dr = MessageBox.Show("Are you sure you would like to reset? \nYOU WILL LOSE YOUR WIN STREAK.", "Are you sure?", MessageBoxButtons.YesNo);
            if (dr == DialogResult.Yes)
            {
                MessageBox.Show("You Lose! The word was: " + wordList[word]);
                gamesPlayed++;
                UpdateMaxStreak();
                currentStreak = 0;
                ResetGame(true);
            }
        }
        private void UpdateMaxStreak() { 
            if (currentStreak > maxStreak) { maxStreak = currentStreak; } 
        }
        private void DisplayEndScreen()
        {
            end.Stats(gamesPlayed, wins, currentStreak, maxStreak, winGuesses);
            end.ShowDialog();
        }
    }
}