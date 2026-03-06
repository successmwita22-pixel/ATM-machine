using System;
using System.Collections.Generic;
using System.Security.Policy;
using System.Text;
using System.Transactions;
using System.Xml.Linq;

namespace ATM_machine
{
    internal class Account
    {
        private bool unlocked = false;
        private double balance;
        private string pin;
        private int accountNumber;
        List<int> accounts;

        public double Balance
        {
           get
            {
                return balance;
            }

         
            set
            {
                balance = value; 
            }
        }

        public string Pin
        {
            get
            {
                return pin;
            }

            set {
                pin = value;
            }
        }

        public int AccountNumber
        {
            get
            {
                return accountNumber; 
            }

            set
            {
                accountNumber = value; 
            }
        }
        public void CheckAccount(int AccountNumber, int Balance, string pin)
        {
           accountNumber = AccountNumber; 

        }


        public Account(string pin, double balance, int accountNumber)
        {
            this.pin = pin;
            this.balance = balance;
            this.accountNumber = accountNumber;
        }

        public bool IsUnLocked() {  return unlocked; }

        public bool Unlock(string pin)
        {
            if (this.pin == pin)
            {
                unlocked = true;
                return true;
            }
            else
            {
                unlocked = false;
                return false;
            }
        }

        //balance
        //public double Balance
        //{
        //    get { return balance; }
        //    set
        //    {
        //        if (this.balance != value)
        //        {
        //            this.balance = value;
        //        }
        //    }
        //}

        //amount 
        public bool Transact(double amount)
        {
           double current_balance = balance - amount;

           if (current_balance < 0)
           {
               return false;
           }
           else
            {
                balance = current_balance;
               return true;
           }
        }
    }
}