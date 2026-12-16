using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class PasswordService : IPasswordService
    {
        public int Post(string value)
        {
            int s = Zxcvbn.Core.EvaluatePassword(value).Score;
            return s;
        }
    }
}
