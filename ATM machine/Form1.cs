namespace ATM_machine
{
    public partial class Form1 : Form
    {
        private Account current_account;
        private bool is_withdrawing = false;
        private bool has_receipt = false;
        List<Account> accounts;


        public Form1()
        {
            InitializeComponent();

            accounts = new List<Account>();
            accounts.Add(new Account("1234", 120000000, 1000)); 
            accounts.Add(new Account("1234", 120000000, 1001)); 
            accounts.Add(new Account("1234", 120000000, 1002)); 
            accounts.Add(new Account("1234", 120000000, 1003)); 
            accounts.Add(new Account("1234", 120000000, 1004)); 
            accounts.Add(new Account("1234", 120000000, 1005)); 
            accounts.Add(new Account("1234", 120000000, 1006));

            foreach (Account account in accounts)
            {
                if (account.AccountNumber == txtDisplay.Text)
                {
                    current_account = account;
                }
            }
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "7";
        }

        private void btnEight_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "8";
        }

        private void btnNine_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "9";
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "4";
        }

        private void btnFive_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "5";
        }

        private void btnSix_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "6";
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "1";
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "2";
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "3";
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            string pin = txtDisplay.Text;

            if (account.Unlock(pin))
            {
                MessageBox.Show("Unlocked!");
                lblMessage.Text = "Choose service.";
                btnA.Enabled = false;

                btnBalance.Enabled = true;
                btnWithdraw.Enabled = true;
                btnWithdrawWithReceipt.Enabled = true;
                //btnConfirm.Enabled = true;
                //btnDeny.Enabled = true;

                txtDisplay.Text = "";
            }
            else
            {
                txtDisplay.Text = "";
                MessageBox.Show("Invalid pin!");
            }
        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            txtDisplay.Text += "0";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            //if (txtDisplay.Text.Length > 0)
            //{
            //    txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            //}

            txtDisplay.Text = "";
        }

        //form window
        private void Form1_Load(object sender, EventArgs e)
        {
            account = new Account( "1000", 12000.0d, 25067);
        }

        //opitions
        private void btnBalance_Click(object sender, EventArgs e)
        {
            //if (account.IsUnLocked())
            //{
            //    txtDisplay.Text = "   BALANCE:\n";
            //    txtDisplay.Text += $"Current: {account.Balance.ToString("C0")}";
            //}

            txtDisplay.Text = "   BALANCE:\n";
            txtDisplay.Text += $"Current: {account.Balance.ToString("C0")}";
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            has_receipt = false;

            lblMessage.Text = "Withdraw: Enter amount";
            txtDisplay.Text = "";
            is_withdrawing = true;
            btnConfirm.Enabled = true;
            btnDeny.Enabled = true;
        }

        private void btnDeny_Click(object sender, EventArgs e)
        {
            is_withdrawing = false;
            btnConfirm.Enabled = false;
            btnDeny.Enabled = false;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {

            if (txtDisplay.Text.Length <= 0)
            {
                MessageBox.Show("Enter amount first.");
                return;
            }

            btnDeny.Enabled = false;
            btnConfirm.Enabled = false;

            double amount = Double.Parse(txtDisplay.Text);

            bool success = account.Transact(amount);

            if (success)
            {
                MessageBox.Show("Successful!");
                txtDisplay.Text = "";
                is_withdrawing = false;

                if (has_receipt)
                {
                    MessageBox.Show("Collect your receipt.");
                    has_receipt = false;
                }

            }
            else
            {
                MessageBox.Show("Insuficient funds.");
                is_withdrawing = false;
            }
        }

        private void btnWithdrawWithReceipt_Click(object sender, EventArgs e)
        {
            btnWithdraw_Click(sender, e);

            has_receipt = true;
        }
    }
}
