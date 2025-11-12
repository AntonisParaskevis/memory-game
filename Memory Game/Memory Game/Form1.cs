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

namespace Memory_Game
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        class Game
        {
            // The player's name and the paths of the files where the player names, the numbers of attempts done in each game and the times each game lasted for are stored in these variables, respectively
            public String player_name, path1, path2, path3;

            // The time passed (in seconds) and the attempts done in the current game are stored in these variables, respectively
            public int time, attemptsDone;

            public void storeInfo(String name, int time, int attemptsDone) 
            {
                // Path of the names.txt file, where the player names are stored
                // All 3 files are stored in C:/Users/[user]/Documents
                path1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "names.txt");

                // Path of the attempts.txt file, where the numbers of attempts done in each game are stored
                path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "attempts.txt");

                // Path of the time.txt file, where the times each game lasted for are stored
                path3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "time.txt");

                // Create a TextWriter variable (using StreamWriter) to open names.txt and append the player's name to it
                TextWriter writeName = new StreamWriter(path1, true);

                // Enter the player's name in the file
                writeName.WriteLine(name);

                // Close the file, we don't need it open anymore
                writeName.Close();

                // Same process for the other 2 files
                TextWriter writeAttempts = new StreamWriter(path2, true); 
                writeAttempts.WriteLine(attemptsDone);
                writeAttempts.Close();

                TextWriter writeTime = new StreamWriter(path3, true);
                writeTime.WriteLine(time);
                writeTime.Close();
            }
        }
        void postGameActions() // Actions taken after the game is finished
                {
                    // The game is over, so set game_is_being_played to "false"
                    game_is_being_played = false;
                    
                    // The time stops running
                    timer1.Enabled = false;

                    // Display a message saying that the player has won the game, which also shows the attempts done and the time passed
                    MessageBox.Show("You won!\n\nTime: " + time + "\n\nAttempts: " + attempts, "Game Completed");

                    // Create an object of the "Game" class, in order to store information about the game using its storeInfo function
                    Game game = new Game(); 

                    // Store the player's name, the time passed (in seconds) and the attempts done into the corresponding files
                    game.player_name = textBox1.Text;
                    game.time = time;
                    game.attemptsDone = attempts;
                    game.storeInfo(game.player_name, game.time, game.attemptsDone);

                    // Reset the attempts counter and the game time to zero, in order to prepare the game for the next playthrough
                    attempts = 0; 
                    time = 0;

                    // Update the GUI elements showing the attempts and the time, respectively
                    label1.Text = "Attempts: 0";
                    label2.Text = "Time: 0";

                    // Re-enable the player name textbox, in order to allow the user to enter a different name, if so desired
                    textBox1.Enabled = true;

                    // Re-enable the start button, in order to allow the user to start a new game
                    button21.Enabled = true;

                    // Re-enable the toolstrip menu items
                    loadImagesToolStripMenuItem.Enabled = true;
                    top10ToolStripMenuItem.Enabled = true;
                }

        // Create an object of the Random class in order to generate random numbers later
        Random random = new Random();

        // A list that contains places occupied by cards
        List<int> occupied_places = new List<int>();

        // A list containing the names of the cards
        List<String> icons = new List<String>() { "agelada.png", "elefantas.png", "gata.png", "gatopardos.png", "kamilopardali.png", "liontari.png", "lykos.png", "skylos.png", "tigris.png", "zebra.png" };

        /* The names of the cards chosen by the player in each attempt will be stored in these 2 variables, respectively
        The contents of these 2 variables are later compared to check if the attempt was successful or not 
        For a successful attempt, the contents of the 2 variables should be the same */
        string choice1, choice2;

        /* The names of the cards are inserted and stored in these variables.
        When a player selects a card, its name, which is stored in the corresponding variable, gets inserted in either choice1 or choice2, to check later if the cards chosen by the player are the same or not*/
        string pic1, pic2, pic3, pic4, pic5, pic6, pic7, pic8, pic9, pic10, pic11, pic12, pic13, pic14, pic15, pic16, pic17, pic18, pic19, pic20;

        /* When the player clicks on a card for the first time in an attempt, the place of the card they clicked on is stored in the card_place variable
        The purpose of that is to save the place of the card, so if the attempt is failed, the program will remember which card the player selected first, so it can close it */
        byte card_place;
        
        /* When the player clicks on a card, the program needs to know whether this card is the first or the second card the player opens during the current attempt
        If the clicked card is the first one, the "clicks" variable is set to 1. If it's the second one, the variable is set to 2
        Depending on the value of "clicks", the program makes the approppriate actions */
        byte clicks = 0;

        // If this variable is set to "true", the game is running
        bool game_is_being_played;

        // The time passed and the number of the user's attempts are stored in these variables, respectively
        int time = 0, attempts = 0;
        private void button21_Click(object sender, EventArgs e) // Start button
        {
            // If the user hasn't entered their name, the game cannot start. Display a message notifying the player about that
            if (String.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("You didn't enter your name in the 'Name' field. Please enter it and try again.", "You didn't enter your name");
            }
            else
            {

            // The toolstrip menu items are disabled so the user can't access them while the game is running, and possibly disrupt the program's operation
            loadImagesToolStripMenuItem.Enabled = false;
            top10ToolStripMenuItem.Enabled = false;

            // Disable the "Start" button while the game is running, so that the player can't start a new game while another game is running, and possibly disrupt the current one
            button21.Enabled = false;

            // The buttons that play the role of the back side of the cards dissapear temporarily, so that the player can take a glimpse of the cards
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
            button6.Visible = false;
            button7.Visible = false;
            button8.Visible = false;
            button9.Visible = false;
            button10.Visible = false;
            button11.Visible = false;
            button12.Visible = false;
            button13.Visible = false;
            button14.Visible = false;
            button15.Visible = false;
            button16.Visible = false;
            button17.Visible = false;
            button18.Visible = false;
            button19.Visible = false;
            button20.Visible = false;
            textBox1.Enabled = false;

            // Empty the occupied_places list so it can be filled again later
            occupied_places.Clear();

            // The game is running, so set game_is_being_played to "true"
            game_is_being_played = true;

            //The game time starts running
            timer1.Enabled = true;

           /*The program randomly decides the places where the cards of each pair of cards will get placed, then places the cards in these places.
           The goal is to shuffle the cards every time we play so every game will be different*/
                foreach (String icon in icons)
                {
                    // The places where the cards will be placed are randomly decided 
                    byte card1_place = (byte)random.Next(1, 21);
                    byte card2_place = (byte)random.Next(1, 21);

                    // The program checks if the first randomly selected place is occupied by a card
                    if (!occupied_places.Contains(card1_place))
                    {
                        // If there is no card in that randomly selected place, it stores the place number in the occupied_places list so that it knows that a card is located in that place
                        occupied_places.Add(card1_place); 
                    }
                    else
                    {
                        do
                        {
                            // Otherwise, it randomly selects a new place and repeats the process until it finds a place with no card
                            card1_place = (byte)random.Next(1, 21); 

                        } while (occupied_places.Contains(card1_place));

                        // Finally, it stores the place number in the occupied_places list
                        occupied_places.Add(card1_place);
                    }

                    // Same process for the second card of the pair
                    if (!occupied_places.Contains(card2_place))
                    {
                        occupied_places.Add(card2_place);
                    }
                    else
                    {
                        do
                        {
                            card2_place = (byte)random.Next(1, 21);
                        } while (occupied_places.Contains(card2_place));

                        occupied_places.Add(card2_place);
                    }

                    // Place the card in the approppriate place
                    switch (card1_place)
                    {
                        case 1:
                            // Enter the card image in the corresponding picturebox element
                            pictureBox1.Image = Image.FromFile(icon);

                            // Enter the name of the image in the corresponding variable. It will be used for checking if the cards that the player selects are the same.
                            pic1 = icon;
                            break;
                        case 2:
                            pictureBox2.Image = Image.FromFile(icon);
                            pic2 = icon;
                            break;
                        case 3:
                            pictureBox3.Image = Image.FromFile(icon);
                            pic3 = icon;
                            break;
                        case 4:
                            pictureBox4.Image = Image.FromFile(icon);
                            pic4 = icon;
                            break;
                        case 5:
                            pictureBox5.Image = Image.FromFile(icon);
                            pic5 = icon;
                            break;
                        case 6:
                            pictureBox6.Image = Image.FromFile(icon);
                            pic6 = icon;
                            break;
                        case 7:
                            pictureBox7.Image = Image.FromFile(icon);
                            pic7 = icon;
                            break;
                        case 8:
                            pictureBox8.Image = Image.FromFile(icon);
                            pic8 = icon;
                            break;
                        case 9:
                            pictureBox9.Image = Image.FromFile(icon);
                            pic9 = icon;
                            break;
                        case 10:
                            pictureBox10.Image = Image.FromFile(icon);
                            pic10 = icon;
                            break;
                        case 11:
                            pictureBox11.Image = Image.FromFile(icon);
                            pic11 = icon;
                            break;
                        case 12:
                            pictureBox12.Image = Image.FromFile(icon);
                            pic12 = icon;
                            break;
                        case 13:
                            pictureBox13.Image = Image.FromFile(icon);
                            pic13 = icon;
                            break;
                        case 14:
                            pictureBox14.Image = Image.FromFile(icon);
                            pic14 = icon;
                            break;
                        case 15:
                            pictureBox15.Image = Image.FromFile(icon);
                            pic15 = icon;
                            break;
                        case 16:
                            pictureBox16.Image = Image.FromFile(icon);
                            pic16 = icon;
                            break;
                        case 17:
                            pictureBox17.Image = Image.FromFile(icon);
                            pic17 = icon;
                            break;
                        case 18:
                            pictureBox18.Image = Image.FromFile(icon);
                            pic18 = icon;
                            break;
                        case 19:
                            pictureBox19.Image = Image.FromFile(icon);
                            pic19 = icon;
                            break;
                        case 20:
                            pictureBox20.Image = Image.FromFile(icon);
                            pic20 = icon;
                            break;
                    }

                    // Same for the second card of the pair
                    switch (card2_place)
                    {
                        case 1:
                            pictureBox1.Image = Image.FromFile(icon);
                            pic1 = icon;
                            break;
                        case 2:
                            pictureBox2.Image = Image.FromFile(icon);
                            pic2 = icon;
                            break;
                        case 3:
                            pictureBox3.Image = Image.FromFile(icon);
                            pic3 = icon;
                            break;
                        case 4:
                            pictureBox4.Image = Image.FromFile(icon);
                            pic4 = icon;
                            break;
                        case 5:
                            pictureBox5.Image = Image.FromFile(icon);
                            pic5 = icon;
                            break;
                        case 6:
                            pictureBox6.Image = Image.FromFile(icon);
                            pic6 = icon;
                            break;
                        case 7:
                            pictureBox7.Image = Image.FromFile(icon);
                            pic7 = icon;
                            break;
                        case 8:
                            pictureBox8.Image = Image.FromFile(icon);
                            pic8 = icon;
                            break;
                        case 9:
                            pictureBox9.Image = Image.FromFile(icon);
                            pic9 = icon;
                            break;
                        case 10:
                            pictureBox10.Image = Image.FromFile(icon);
                            pic10 = icon;
                            break;
                        case 11:
                            pictureBox11.Image = Image.FromFile(icon);
                            pic11 = icon;
                            break;
                        case 12:
                            pictureBox12.Image = Image.FromFile(icon);
                            pic12 = icon;
                            break;
                        case 13:
                            pictureBox13.Image = Image.FromFile(icon);
                            pic13 = icon;
                            break;
                        case 14:
                            pictureBox14.Image = Image.FromFile(icon);
                            pic14 = icon;
                            break;
                        case 15:
                            pictureBox15.Image = Image.FromFile(icon);
                            pic15 = icon;
                            break;
                        case 16:
                            pictureBox16.Image = Image.FromFile(icon);
                            pic16 = icon;
                            break;
                        case 17:
                            pictureBox17.Image = Image.FromFile(icon);
                            pic17 = icon;
                            break;
                        case 18:
                            pictureBox18.Image = Image.FromFile(icon);
                            pic18 = icon;
                            break;
                        case 19:
                            pictureBox19.Image = Image.FromFile(icon);
                            pic19 = icon;
                            break;
                        case 20:
                            pictureBox20.Image = Image.FromFile(icon);
                            pic20 = icon;
                            break;
                    }
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Each passing second, increase the time by 1
            time++;

            //Update appropriately the GUI element that shows the time
            label2.Text = "Time: " + time;

            // After 3 seconds, the cards are flipped. Programmaticaly, the buttons that play the role of the back side of the cards appear
            if (time == 3)
            {
                button1.Visible = true;
                button2.Visible = true;
                button3.Visible = true;
                button4.Visible = true;
                button5.Visible = true;
                button6.Visible = true;
                button7.Visible = true;
                button8.Visible = true;
                button9.Visible = true;
                button10.Visible = true;
                button11.Visible = true;
                button12.Visible = true;
                button13.Visible = true;
                button14.Visible = true;
                button15.Visible = true;
                button16.Visible = true;
                button17.Visible = true;
                button18.Visible = true;
                button19.Visible = true;
                button20.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                // Count the clicks done in a single attempt so the program knows whether the player opens the first or the second card during the current attempt
                clicks++;

                if (clicks == 1) // If it's the first card opened in the current attempt
                {
                    // Flip the card to reveal its front side. Programmaticaly, the button that plays the role of the back side of the card disappears, in order to reveal the image behind it
                    button1.Visible = false;

                    // The name of the card is entered into the choice1 variable, in order to be compared later with the name of the second card that the player will choose
                    choice1 = pic1;

                    // Store the place of the card in the card_place variable, so in case of a failed attempt, the appropriate cards will close
                    card_place = 1;
                }
                if (clicks == 2) // If it's the second card opened in the current attempt
                {
                    // Flip the card to reveal its front side. Programmaticaly, the button that plays the role of the back side of the card disappears, in order to reveal the image behind it
                    button1.Visible = false;

                    // The name of the card is entered into the choice2 variable, in order to be compared with the name of the card that the player opened previously
                    choice2 = pic1;

                    // Reset clicks to zero, so the program will be able to count without bugs the clicks that will be done in the next attempt
                    clicks = 0;

                    // Increase the number of attempts by 1
                    attempts++;

                    // Update the GUI element that shows the attempts number
                    label1.Text = "Attempts: " + attempts;

                    // If an attempt is failed, meaning that the cards that the player chose are different, close both cards
                    if (choice1 != choice2)
                    {
                        // Wait for 0,7 seconds, just to show the player that their attempt was failed
                        Task.Delay(700).Wait();

                        // Flip back the card. Programmaticaly, make the button that plays the role of the back side reappear
                        button1.Visible = true;

                        // Then, find the other card that the player opened in the beginning of the current attempt, and flip it back as well by making the button that plays the role of the back side reappear
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    /* If all cards have been opened, finish the game
                     Programmaticaly, we check if no card has its back side visible, meaning that all cards are open (front side visible) */
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        // Same for all the other cards
        private void button2_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button2.Visible = false;
                    choice1 = pic2;
                    card_place = 2;
                }
                if (clicks == 2)
                {
                    button2.Visible = false;
                    choice2 = pic2;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button2.Visible = true;
                        if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button3.Visible = false;
                    choice1 = pic3;
                    card_place = 3;
                }
                if (clicks == 2)
                {
                    button3.Visible = false;
                    choice2 = pic3;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button3.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button4.Visible = false;
                    choice1 = pic4;
                    card_place = 4;
                }
                if (clicks == 2)
                {
                    button4.Visible = false;
                    choice2 = pic4;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button4.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button5.Visible = false;
                    choice1 = pic5;
                    card_place = 5;
                }
                if (clicks == 2)
                {
                    button5.Visible = false;
                    choice2 = pic5;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button5.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();

                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button6.Visible = false;
                    choice1 = pic6;
                    card_place = 6;
                }
                if (clicks == 2)
                {
                    button6.Visible = false;
                    choice2 = pic6;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button6.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button7.Visible = false;
                    choice1 = pic7;
                    card_place = 7;
                }
                if (clicks == 2)
                {
                    button7.Visible = false;
                    choice2 = pic7;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button7.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }


            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button8.Visible = false;
                    choice1 = pic8;
                    card_place = 8;
                }
                if (clicks == 2)
                {
                    button8.Visible = false;
                    choice2 = pic8;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button8.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();

                    }
                }
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button9.Visible = false;
                    choice1 = pic9;
                    card_place = 9;
                }
                if (clicks == 2)
                {
                    button9.Visible = false;
                    choice2 = pic9;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button9.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button10.Visible = false;
                    choice1 = pic10;
                    card_place = 10;
                }
                if (clicks == 2)
                {
                    button10.Visible = false;
                    choice2 = pic10;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button10.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button11.Visible = false;
                    choice1 = pic11;
                    card_place = 11;
                }
                if (clicks == 2)
                {
                    button11.Visible = false;
                    choice2 = pic11;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button11.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button12.Visible = false;
                    choice1 = pic12;
                    card_place = 12;
                }
                if (clicks == 2)
                {
                    button12.Visible = false;
                    choice2 = pic12;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button12.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button13.Visible = false;
                    choice1 = pic13;
                    card_place = 13;
                }
                if (clicks == 2)
                {
                    button13.Visible = false;
                    choice2 = pic13;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button13.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button14.Visible = false;
                    choice1 = pic14;
                    card_place = 14;
                }
                if (clicks == 2)
                {
                    button14.Visible = false;
                    choice2 = pic14;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button14.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button15.Visible = false;
                    choice1 = pic15;
                    card_place = 15;
                }
                if (clicks == 2)
                {
                    button15.Visible = false;
                    choice2 = pic15;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button15.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button16.Visible = false;
                    choice1 = pic16;
                    card_place = 16;
                }
                if (clicks == 2)
                {
                    button16.Visible = false;
                    choice2 = pic16;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button16.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button17.Visible = false;
                    choice1 = pic17;
                    card_place = 17;
                }
                if (clicks == 2)
                {
                    button17.Visible = false;
                    choice2 = pic17;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button17.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button18.Visible = false;
                    choice1 = pic18;
                    card_place = 18;
                }
                if (clicks == 2)
                {
                    button18.Visible = false;
                    choice2 = pic18;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button18.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button19.Visible = false;
                    choice1 = pic19;
                    card_place = 19;
                }
                if (clicks == 2)
                {
                    button19.Visible = false;
                    choice2 = pic19;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button19.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                        else if (card_place == 20)
                        {
                            button20.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            if (game_is_being_played)
            {
                clicks++;
                if (clicks == 1)
                {
                    button20.Visible = false;
                    choice1 = pic20;
                    card_place = 20;
                }
                if (clicks == 2)
                {
                    button20.Visible = false;
                    choice2 = pic20;
                    clicks = 0;
                    attempts++;
                    label1.Text = "Attempts: " + attempts;
                    if (choice1 != choice2)
                    {
                        Task.Delay(700).Wait();
                        button20.Visible = true;
                        if (card_place == 2)
                        {
                            button2.Visible = true;
                        }
                        else if (card_place == 3)
                        {
                            button3.Visible = true;
                        }
                        else if (card_place == 4)
                        {
                            button4.Visible = true;
                        }
                        else if (card_place == 5)
                        {
                            button5.Visible = true;
                        }
                        else if (card_place == 6)
                        {
                            button6.Visible = true;
                        }
                        else if (card_place == 7)
                        {
                            button7.Visible = true;
                        }
                        else if (card_place == 8)
                        {
                            button8.Visible = true;
                        }
                        else if (card_place == 9)
                        {
                            button9.Visible = true;
                        }
                        else if (card_place == 10)
                        {
                            button10.Visible = true;
                        }
                        else if (card_place == 11)
                        {
                            button11.Visible = true;
                        }
                        else if (card_place == 12)
                        {
                            button12.Visible = true;
                        }
                        else if (card_place == 13)
                        {
                            button13.Visible = true;
                        }
                        else if (card_place == 14)
                        {
                            button14.Visible = true;
                        }
                        else if (card_place == 15)
                        {
                            button15.Visible = true;
                        }
                        else if (card_place == 16)
                        {
                            button16.Visible = true;
                        }
                        else if (card_place == 17)
                        {
                            button17.Visible = true;
                        }
                        else if (card_place == 18)
                        {
                            button18.Visible = true;
                        }
                        else if (card_place == 19)
                        {
                            button19.Visible = true;
                        }
                        else if (card_place == 1)
                        {
                            button1.Visible = true;
                        }
                    }
                    if (button1.Visible == false && button2.Visible == false && button3.Visible == false && button4.Visible == false && button5.Visible == false && button6.Visible == false && button7.Visible == false && button8.Visible == false && button9.Visible == false && button10.Visible == false && button11.Visible == false && button12.Visible == false && button13.Visible == false && button14.Visible == false && button15.Visible == false && button16.Visible == false && button17.Visible == false && button18.Visible == false && button19.Visible == false && button20.Visible == false)
                    {
                        postGameActions();
                    }
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // The path of the names.txt file. This is where the player names are stored
            string path1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "names.txt");
            
            // If the file doesn't exist, create it
            if (!File.Exists(path1))
            {
                File.Create(path1);
            }

            // The path of the attempts.txt file. This is where the number of attempts each player did is stored
            String path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "attempts.txt");

            // If the file doesn't exist, create it
            if (!File.Exists(path2))
            {
                File.Create(path2);
            }

            // The path of the time.txt file. This is where the time (in seconds) each player needed to complete the game is stored
            String path3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "time.txt");

            // If the file doesn't exist, create it
            if (!File.Exists(path3))
            {
                File.Create(path3);
            }
        }

        private void top10ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // The player names are stored in this list
            List<string> playernames = new List<string>();

            // The numbers of attempts that the players did are stored in this list
            List<int> attemptsNum = new List<int>();

            // Define and initialize a variable in which the names of the top 10 players, along with their attempt numbers are stored
            string top10 = "";
            
            // Define 2 variables which will be used in the process of adding the player names and the attempts numbers in the playernames and attemptsNum lists, respectively
            string nameLine, attemptsLine;

            // The path of the names.txt file. This is where the player names are stored
            string path1 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "names.txt");

            // The path of the attempts.txt file. This is where the number of attempts each player did is stored
            string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDoc‌​uments), "attempts.txt");

            //Create and initialize an object of the StreamReader class called "name", which is used to read the contents of the names.txt file
            StreamReader name = new StreamReader(path1);

            //Create and initialize an object of the StreamReader class called "attempts", which is used to read the contents of the attempts.txt file
            StreamReader attempts = new StreamReader(path2);

            /* Add all player names in the playernames list
             In the names.txt file, each line contains a single name
            In this while loop, the program reads each individual line, which contains a name each, and adds it in the playernames list
            The process stops when the program encounters an empty line, in this case the end of the file, since there is no empty line between any 2 names in the middle of the file
            */
            while ((nameLine = name.ReadLine()) != null)
            {
                playernames.Add(nameLine);
            }

            /* Add all numbers of attempts in the attemptsNum list
             In the attempts.txt file, each line contains a single attempts number
            In this while loop, the program reads each individual line, which contains an attempts number each, converts it into a number, and adds it in the attemptsNum list
            The process stops when the program encounters an empty line, in this case the end of the file, since there is no empty line between any 2 attempts numbers in the middle of the file
            */
            while ((attemptsLine = attempts.ReadLine()) != null)
            {
                attemptsNum.Add(int.Parse(attemptsLine));
            }

            /* Utilize the bubble sort algorithm in order to find the top 10 players. The less attempts a player takes, the higher they'll be in the ranking
             If there is only one player that has played before, do not enter the bubble sort at all */
            if (attemptsNum.Count > 1)
            {
                // We define these 2 variables, which will be used auxiliarily during the value-swapping process in the bubble sort algorithm
                string tempNames;
                int tempAttempts;

                for (int i = 0; i < attemptsNum.Count; i++)
                {
                    for (int j = 0 ; j < attemptsNum.Count-1; j++)
                    {
                        if (attemptsNum[j] > attemptsNum[j + 1])
                        {
                            tempAttempts = attemptsNum[j + 1];
                            attemptsNum[j + 1] = attemptsNum[j];
                            attemptsNum[j] = tempAttempts;
                            tempNames = playernames[j + 1];
                            playernames[j + 1] = playernames[j];
                            playernames[j] = tempNames;
                        }
                    }
                }
            }

            // If 10 or more players have ever played, display the top 10 players
            // Programmatically, count how many attempts numbers are there. Each one = 1 player, even if a player has played multiple times
            if (attemptsNum.Count >= 10)
            {
                // Concatenate a header for the top 10 list into the contents of the top10 variable
                top10 += "Position        Player         Attempts\n\n";

                // Concatenate the player's place in the ranking, their name, and their attempts number into the contents of the top10 variable
                for (int i = 0; i < 10; i++) 
                {
                    top10 += i + 1 + ".               " + playernames[i] + "                     " + attemptsNum[i]+"\n\n";
                }

                // Display the top 10 players by using a messagebox
                MessageBox.Show(top10, "Top 10");
            }

            // If no game has been played yet, show a message saying that no game has been played yet
            else if (attemptsNum.Count == 0)
            {
                MessageBox.Show("No game has been played yet", "Top 10");
            }

            // If only 1 player has played ever, display them in the ranking
            else if (attemptsNum.Count == 1)
            {
                // Concatenate a header for the top 10 list into the contents of the top10 variable
                top10 += "Position        Player         Attempts\n\n";

                // Concatenate the player's place in the ranking, their name, and their attempts number into the contents of the top10 variable
                top10 += "1.                " + playernames[0] + "                     " + attemptsNum[0];

                // Display the top 10 players (well, the only player in this case) by using a messagebox
                MessageBox.Show(top10, "Top 10");
            }

            // If less than 10 players have ever played, display them all in the ranking
            else if (attemptsNum.Count < 10)
            {
                // Concatenate a header for the top 10 list into the contents of the top10 variable
                top10 += "Position        Player         Attempts\n\n";

                // Concatenate the player's place in the ranking, their name, and their attempts number into the contents of the top10 variable
                for (int i = 0; i < attemptsNum.Count; i++)
                {
                    top10 += i + 1 + ".               " + playernames[i] + "                     " + attemptsNum[i] + "\n\n";
                }

                // Display the top 10 players (well, all players in this case) by using a messagebox
                MessageBox.Show(top10, "Top 10");
            }
        }

        private void loadImagesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Prepare a folder browser dialog to let the user select a folder that contains images to insert into the game
            FolderBrowserDialog newDialog = new FolderBrowserDialog();

            // Show the folder browser dialog and capture whether the user clicked OK or Cancel
            DialogResult dr = newDialog.ShowDialog();

            if (dr == DialogResult.OK && !string.IsNullOrWhiteSpace(newDialog.SelectedPath))
            {
                /*Define and initialize the iconsAdded variable, in which we record how many external icons have been loaded into the game 
                 The new icons must be 10 or more; we don't want to mix default and imported icons in the game, therefore the imported icons can't be less than 10
                In case the imported icons are less than 10, they're discarded and the default icons are loaded back */
                byte iconsAdded = 0;

                /* Clear the icons list, which contains the default icon names, so it can be filled with the names of new, imported icons
                 Keeping the default icon names while adding the names of the imported ones will result in the imported icons not appearing in the game at all*/
                icons.Clear();

                /* Add in the filenames array the names of all the icons contained in the directory that the user selected
                 The eligible extensions for the files that will be inserted into the program are jpg, png, bmp and gif
                 A check will be performed for each file, to determine whether its extension is one of the eligible ones
                 If its extension is one of the eligible ones, it eventually gets inserted*/
                string[] filenames = Directory.GetFiles(newDialog.SelectedPath);

                foreach(string filename in filenames) 
                {
                    // Create and initialize an object of the FileInfo class, which will be used to retrieve the extension of each file
                    FileInfo file_info = new FileInfo(filename);

                    // Retrieve the file's extension
                    string extension = file_info.Extension;

                    if(extension == ".jpg" || extension == ".png" || extension == ".bmp" || extension == ".gif") 
                    {
                        // Add the file name in the icons list
                        icons.Add(filename);

                        // Increase the iconsAdded counter by 1
                        iconsAdded++;

                        // If 10 image names get added, stop the process of adding image names. No more are needed
                        if (iconsAdded == 10)
                        { 
                            break; 
                        }
                    }
                }

                // If the icon names added are less than 10, load back the original images, and show a message notifying the user about that
                if (icons.Count < 10)
                {
                    icons.Clear();
                    icons.Add("agelada.png");
                    icons.Add("elefantas.png");
                    icons.Add("gata.png");
                    icons.Add("gatopardos.png");
                    icons.Add("kamilopardali.png");
                    icons.Add("liontari.png");
                    icons.Add("lykos.png");
                    icons.Add("skylos.png");
                    icons.Add("tigris.png");
                    icons.Add("zebra.png");
                    MessageBox.Show("The folder you chose doesn't have enough images. It needs to have at least 10. The default images have stayed.", "Not enough images");
                }

                // Otherwise, notify the user that the new images have been successfully added
                else
                {
                    MessageBox.Show("The new images have been successfully loaded.", "Images loaded successfully");
                }
            }
            
        }
    }
}
