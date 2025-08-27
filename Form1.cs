namespace Calculator_Template
{
    public partial class Form1 : Form
    {
        private double result;
        private string operation = "";
        private bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void AppendDigit(string digit)
        {
            if (isNewNumber)
            {
                // Prevent leading zeros unless the digit is non-zero
                if (digit == "0" && displayBox.Text == "0")
                {
                    return; // Do nothing if trying to append zero to "0"
                }
                displayBox.Text = digit;
                isNewNumber = false;
            }
            else
            {
                // Prevent multiple leading zeros
                if (displayBox.Text == "0" && digit == "0")
                {
                    return; // Do nothing if current text is "0" and trying to append another "0"
                }
                // If current text is "0" and digit is non-zero, overwrite "0"
                if (displayBox.Text == "0" && digit != "0")
                {
                    displayBox.Text = digit;
                }
                else
                {
                    displayBox.Text += digit;
                }
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            AppendDigit("0");
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            AppendDigit("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            AppendDigit("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            AppendDigit("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            AppendDigit("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            AppendDigit("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            AppendDigit("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            AppendDigit("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            AppendDigit("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            AppendDigit("9");
        }

        private void decimalBtn_Click(object sender, EventArgs e)
        {
            if (!displayBox.Text.Contains("."))
            {
                if (isNewNumber)
                {
                    displayBox.Text = "0.";
                    isNewNumber = false;
                }
                else
                {
                    displayBox.Text += ".";
                }
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            displayBox.Text = "0";
            result = 0;
            operation = "";
            isNewNumber = true;
        }

        private bool TryGetNumber(out double number)
        {
            if (double.TryParse(displayBox.Text, out number))
            {
                return true;
            }
            MessageBox.Show("Please enter a valid number.", "Invalid Input");
            return false;
        }

        private void PerformOperation(string newOperation)
        {
            if (!TryGetNumber(out double num))
            {
                return;
            }

            if (operation != "" && !isNewNumber)
            {
                switch (operation)
                {
                    case "add":
                        result += num;
                        break;
                    case "minus":
                        result -= num;
                        break;
                    case "times":
                        result *= num;
                        break;
                    case "divide":
                        if (num == 0)
                        {
                            MessageBox.Show("Cannot divide by zero.", "Error");
                            clearBtn_Click(null, null);
                            return;
                        }
                        result /= num;
                        break;
                }
                displayBox.Text = result.ToString();
            }
            else
            {
                result = num;
            }

            operation = newOperation;
            isNewNumber = true;
        }

        private void plusBtn_Click(object sender, EventArgs e)
        {
            PerformOperation("add");
        }

        private void minusBtn_Click(object sender, EventArgs e)
        {
            PerformOperation("minus");
        }

        private void timesBtn_Click(object sender, EventArgs e)
        {
            PerformOperation("times");
        }

        private void divideBtn_Click(object sender, EventArgs e)
        {
            PerformOperation("divide");
        }

        private void equalBtn_Click(object sender, EventArgs e)
        {
            if (!TryGetNumber(out double num))
            {
                return;
            }

            switch (operation)
            {
                case "add":
                    result += num;
                    break;
                case "minus":
                    result -= num;
                    break;
                case "times":
                    result *= num;
                    break;
                case "divide":
                    if (num == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.", "Error");
                        clearBtn_Click(null, null);
                        return;
                    }
                    result /= num;
                    break;
                default:
                    result = num;
                    break;
            }

            displayBox.Text = result.ToString();
            operation = "";
            isNewNumber = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}