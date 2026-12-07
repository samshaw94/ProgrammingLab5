namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Sam Shaw
         * Date: December 2025
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: 
         * */
        const string MYNAME = "Sam Shaw";  //change to your name

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;

            //add your name to end of form title
            Text += MYNAME;

        } // end form load

        private void btnClear_Click(object sender, EventArgs e)
        {
            //call the function
            ClearOneRoll();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //call the function
            ClearStats();
        }

        private void btnRollDice_Click(object sender, EventArgs e)
        {
            int dice1, dice2;
            //call ftn RollDice, placing returned number into integers
            dice1 = RollDice();
            dice2 = RollDice();
            //place integers into labels
            lblDice1.Text = dice1.ToString();
            lblDice2.Text = dice2.ToString();

            // call ftn GetName sending total and returning name
            string name = GetName(dice1 + dice2);

            //display name in label
            lblRollName.Text = name;
        }



        /* Name: ClearOneRoll
        *  Sent: nothing
        *  Return: nothing
        *  Clear the labels */
        private void ClearOneRoll()
        {
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
        }


        /* Name: ClearStats
        *  Sent: nothing
        *  Return: nothing
        *  Reset nud to minimum value, chkbox unselected, 
        *  clear labels and listbox */
        private void ClearStats()
        {
            //reset nud to minimum value
            nudNumber.Text = "50";
            //unselect chkbox
            chkSeed.Checked = false;
            //clear labels and listbox
            lblDice1.Text = "";
            lblDice2.Text = "";
            lblRollName.Text = "";
            lstMarks.Items.Clear();
            lblAverage.Text = "";
            lblFail.Text = "";
            lblPass.Text = "";
        }


        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
            //return random number between 1 and 6
            return rand.Next(1, 7);
        }


        /* Name: GetName
        * Sent: 1 integer (total of dice1 and dice2) 
        * Return: string (name associated with total) 
        * Finds the name of dice roll based on total.
        * Use a switch statement with one return only
        * Names: 2 = Snake Eyes
        *        3 = Litle Joe
        *        5 = Fever
        *        7 = Most Common
        *        9 = Center Field
        *        11 = Yo-leven
        *        12 = Boxcars
        * Anything else = No special name*/
        private string GetName(int total)
        {
            string name = "";
            switch (total)
            {
                case 2:
                    name = "Snake Eyes";
                    break;
                case 3:
                    name = "Little Joe";
                    break;
                case 5:
                    name = "Fever";
                    break;
                case 7:
                    name = "Most Common";
                    break;
                case 9:
                    name = "Center Field";
                    break;
                case 11:
                    name = "Yo-leven";
                    break;
                case 12:
                    name = "Boxcars";
                    break;
                default:
                    name = "No special name";
                    break;
            }
            return name;
        }

        private void btnSwapNumbers_Click(object sender, EventArgs e)
        {
            //call ftn DataPresent twice sending string returning boolean
            bool data1Present = DataPresent(lblDice1.Text);
            bool data2Present = DataPresent(lblDice2.Text);

            //if data present in both labels, call SwapData sending both strings
            if (data1Present && data2Present)
            {
                string newDice1, newDice2;
                //split the returned string into two separate strings
                //swap the data and return the new values
                string swappedData = SwapData(lblDice1.Text, lblDice2.Text, out newDice1, out newDice2);
                //put the swapped values back into the labels
                lblDice1.Text = newDice1;
                lblDice2.Text = newDice2;
            }
            //if data in either 
            if (!data1Present || !data2Present)
            {
                MessageBox.Show("Roll the dice", "data missing");
            }
        }

        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string data)
        {
            //return true if string is not empty, false if it is
            return !string.IsNullOrEmpty(data);
        }

        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private string SwapData(string data1, string data2, out string newData1, out string newData2)
        {
            //swap the two strings
            string temp = data1;
            data1 = data2;
            data2 = temp;
            newData1 = data1;
            newData2 = data2;
            return data1 + "," + data2; //return swapped values as a single string
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            //declare variables and array
            int numMarks = (int)nudNumber.Value;
            int[] marks = new int[numMarks];
            double average;
            int passCount;
            int failCount;
            int index = 0;
            //check if seed value
            if (chkSeed.Checked)
            {
                rand = new Random(1000);
            }
            //clear listbox
            lstMarks.Items.Clear();
            //fill array using random number
            while (index < marks.Length)
            {
               
                marks[index] = rand.Next(40, 101);
                
                lstMarks.Items.Add(marks[index]);

                index++;
            }

            //call CalcStats sending and returning data
            CalcStats(marks, out average, out passCount, out failCount);
            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 
            lblAverage.Text = average.ToString("F2");
            lblPass.Text = passCount.ToString();
            lblFail.Text = failCount.ToString();

        } // end Generate click

        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            if (radOneRoll.Checked)
            {
                //hide groupbox for mark stats
                grpMarkStats.Hide();
                grpOneRoll.Show();
                ClearStats();
            }
            else
            {
                //show groupbox for mark stats
                grpOneRoll.Hide();
                grpMarkStats.Show();
                ClearStats();
            }
        }

        private void chkSeed_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeed.Checked)
            {
               DialogResult selection = MessageBox.Show("Are you sure you want to use a seed value?", "ConfirmSeed Value", MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question);

                if (selection == DialogResult.No)
                {
                    chkSeed.Checked = false;
                }
            }
        }
        

        /* Name: CalcStats
        * Sent: array and 2 integers
        * Return: average (double) 
        * Run a foreach loop through the array.
        * Passmark is 60%
        * Calculate average and count how many marks pass and fail
        * The pass and fail values must also get returned for display*/
        private double CalcStats(int[] marks, out double average, out int passCount, out int failCount)
        {
            average = 0;
            passCount = 0;
            failCount = 0;
            foreach (int mark in marks)
            {
                average += mark;
                if (mark >= 60)
                {
                    passCount++;
                }
                else
                {
                    failCount++;
                }
            }
            average /= marks.Length; // Calculate the average
            return average;
        }
    }
}
