using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary3
{
    public class Bank
    {
        public Account CreateAccount(string id)
        {
            // 審查id, 雙証件
            return new Account(id);
        }
    }
}
