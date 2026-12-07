using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp13
{
    public interface IMultiplicationView
    {
        event EventHandler NewExampleRequested;

        void ShowExample(int first, int second, int result);
    }
}
