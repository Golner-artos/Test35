using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp13
{
    public class MultiplicationModel
    {
        private Random random;
        private int first;
        private int second;

        public MultiplicationModel()
        {
            random = new Random();
        }

        public int First
        {
            get { return first; }
        }

        public int Second
        {
            get { return second; }
        }

        public int Result
        {
            get { return first * second; }
        }

        public void GenerateNew()
        {
            first = random.Next(1, 11);
            second = random.Next(1, 11);
        }
    }
}
