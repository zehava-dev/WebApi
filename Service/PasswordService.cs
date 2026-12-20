using System;
using System.Collections.Generic;
using System.Text;

namespace Service
{
    public class PasswordService : IPasswordService
    {
        private const int LowestScore = 0;

        public int Post(string value)
        {
            // Zxcvbn throws on an empty string.
            if (string.IsNullOrEmpty(value))
                return LowestScore;

            int s = Zxcvbn.Core.EvaluatePassword(value).Score;
            return s;
        }
    }
}
