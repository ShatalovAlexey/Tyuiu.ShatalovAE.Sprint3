using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShatalovAE.Sprint3.Task3.V14.Lib
{
    public class DataService : ISprint3Task3V14
    {
        public string ReplaceCharInString(string value, char replaceable, char replacement)
        {
            string res = "";
            foreach (char chr in value)
            {
                if (chr == replaceable)
                {
                    res += replacement;
                }
                else
                {
                    res += chr;
                }
            }
            return res;
        }
    }
}
