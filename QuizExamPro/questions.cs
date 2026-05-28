using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    public class Question
    {
        public string Text { get; set; }
        public string[] Answers { get; set; } = new string[4];
        public char Correct { get; set; }
    }
}




