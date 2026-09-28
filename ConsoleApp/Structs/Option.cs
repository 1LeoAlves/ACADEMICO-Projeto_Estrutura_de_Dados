using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp.Structs
{
    public struct Option(string opt)
    {
        public string? opt = opt;
        public int delay = 0;
    }
}
