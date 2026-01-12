// Text Search Engine: Create a multi-threaded application that searches for a specific word in all lines of a given string.
// Each thread should search in one line in the string. If one thread finds the word, all threads should stop searching.


namespace TextSearchEngine
{
    internal class Program
    {
        static bool found = false;
        static object obj= new object();
        static void searchWord(string text , string word)
        {
            string[] words = text.Split(' ');
            foreach (string w in words)
            {
                if (found) return;
                if (w.ToLower() == word.ToLower())
                {
                    lock (obj)
                    {
                        found = true;
                    }
                    return;
                }
            } 
        }

        static void Main(string[] args)
        {
            string text = "This is the first line with no special word.\r\nA quick brown fox jumps over the lazy dog.\r\nneedle found here in line three.\r\nNothing important on this line.\r\nAnother ordinary line.\r\nneedle appears again on this line too.\r\nEnd of the short sample.\r\nLast line without the word.\r\nJust one more line.\r\nFinal small-sample line.\r\n";
            string word = "first";
            string w2 = "Final";
            //searchWord(text, w2);

            List<Thread> threads = new List<Thread>();

            string[] lines = text.Split("\n");



            foreach (string line in lines)
            {
                Thread th = new Thread(t => searchWord(line, "bla bla"));
                threads.Add(th);
                th.Start();
               // th.Join();
              
            }

            foreach (Thread th in threads)
            {
                th.Join();
            }



            Console.WriteLine(found);

            //Thread th1 = new Thread(t => searchWord(text, word));
            //th1.Start();
            //th1.Join();
            //Console.WriteLine(found);


        }
    }
}
