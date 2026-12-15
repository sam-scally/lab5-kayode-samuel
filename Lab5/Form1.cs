namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /* Name: Samuel Kayode
         * Date: 14 december 2026
         * This program rolls one dice or calculates mark stats.
         * Link to your repo in GitHub: https://github.com/sam-scally/lab5-kayode-samuel.git
         * */

        //class-level random object
        Random rand = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            //select one roll radiobutton
            radOneRoll.Checked = true;
            //add your name to end of form title
            this.Text += "Samuel Kayode";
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
            string rollName = GetName(dice1 + dice2);

            //display name in label
            lblRollName.Text = rollName;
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
            nudNumber.Value = nudNumber.Minimum;
            chkSeed.Checked = false;
            lblPass.Text = "";
            lblAverage.Text = "";
            lblFail.Text = "";
            lstMarks.Items.Clear();
        }

        /* Name: RollDice
        * Sent: nothing
        * Return: integer (1-6)
        * Simulates rolling one dice */
        private int RollDice()
        {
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
                    name = "Litle Joe";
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
            bool hasDice1 = DataPresent(lblDice1.Text);
            bool hasDice2 = DataPresent(lblDice2.Text);
            //if data present in both labels, call SwapData sending both strings
            if (hasDice1 && hasDice2)
            {
                string first = lblDice1.Text;
                string second = lblDice2.Text;
                SwapData(ref first, ref second);

                //put data back into labels
                lblDice1.Text = first;
                lblDice2.Text = second;
            }
            else
            {
                //if data not present in either label display error msg
                MessageBox.Show("Roll the dice", "Data Missing");
            }
        }


        /* Name: DataPresent
        * Sent: string
        * Return: bool (true if data, false if not) 
        * See if string is empty or not*/
        private bool DataPresent(string text)
        {
            return text.Length > 0;
        }


        /* Name: SwapData
        * Sent: 2 strings
        * Return: none 
        * Swaps the memory locations of two strings*/
        private void SwapData(ref string first, ref string second)
        {
            string temp = first;
            first = second;
            second = temp;
        }
        private void btnGenerate_Click(object sender, EventArgs e)  
        {
            //declare variables and array
            int count = Convert.ToInt32(nudNumber.Value);
            int[] marks = new int [count];
            int pass = 0, fail = 0;
            double average;
            int counter=0;


            //check if seed value
            if (chkSeed.Checked)
            {
                rand = new Random(1000);
            }
            //fill array using random number
            lstMarks.Items.Clear();
            while (counter < count)
            {
                marks[counter] = rand.Next(40, 101);
                lstMarks.Items.Add(marks[counter]);
                counter++;
            }
            //call CalcStats sending and returning data
            average = CalcStats(marks, ref pass, ref fail);
            //display data sent back in labels - average, pass and fail
            // Format average always showing 2 decimal places 
            lblAverage.Text = average.ToString();
            lblPass.Text = pass.ToString();
            lblFail.Text = fail.ToString();


        } // end Generate click



        private void radOneRoll_CheckedChanged(object sender, EventArgs e)
        {
            if (radOneRoll.Checked)
            {
                grpOneRoll.Visible = true;
                grpMarkStats.Visible = false;
                ClearOneRoll();
            }
            else
            {
                //show the groupbox for the selected radiobutton and clear the other one
                grpOneRoll.Visible = false;
                grpMarkStats.Visible = true;
                ClearStats();
            }
        }

        private void radOneRoll_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void radRollStats_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSeed.Checked)
            {
                DialogResult result = MessageBox.Show("Are you sure you want a seed value", "Confirm Seed Value", MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if (result ==  DialogResult.No)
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
        private double CalcStats(int[] marks, ref int pass, ref int fall)
        {
            int total = 0;
            foreach (int mark in marks)
            {
                total += mark;
                if (mark >= 60)
                {
                    pass++;
                }
                else
                {
                    fall++;
                }

            }
            return (double)total / marks.Length;
        }
    }
}
