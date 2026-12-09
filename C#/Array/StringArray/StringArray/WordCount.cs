using System;
namespace StringArray
{
    internal class WordCount
    {
        public static void Main2(string[] args)
        {
            int wordCnt = 0;
            string s = "Hello I'm Puja Kurde from Pune.";
            wordCnt = s.Split(" ").Length;
            Console.WriteLine("Word Count in the Sentence: "+wordCnt);
        }
    }
}