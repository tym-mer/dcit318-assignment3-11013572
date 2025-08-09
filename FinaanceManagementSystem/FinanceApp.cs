using System;
using System.Collections.Generic;
using FinanceManagementSystem.Models;
using FinanceManagementSystem.Processors;

namespace FinanceManagementSystem
{
    public class FinanceApp
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public void Run()
        {
            // Create account
            var account = new SavingsAccount("ACC123", 1000m);

            // Create transactions
            var t1 = new Transaction(1, DateTime.Now, 200m, "Groceries");
            var t2 = new Transaction(2, DateTime.Now, 150m, "Utilities");
            var t3 = new Transaction(3, DateTime.Now, 50m, "Entertainment");

            // Process transactions
            var mobileMoney = new MobileMoneyProcessor();
            var bankTransfer = new BankTransferProcessor();
            var cryptoWallet = new CryptoWalletProcessor();

            mobileMoney.Process(t1);
            bankTransfer.Process(t2);
            cryptoWallet.Process(t3);

            // Apply transactions to account
            account.ApplyTransaction(t1);
            account.ApplyTransaction(t2);
            account.ApplyTransaction(t3);

            // Store transactions
            _transactions.AddRange(new[] { t1, t2, t3 });
        }
    }
}
