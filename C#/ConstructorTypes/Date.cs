using System;

namespace DateApp
{
    internal class Date
    {
        private int dd, mm, yy;

        public int DD
        {
            get { return dd; }
            set { dd = value; }
        }

        public int MM
        {
            get { return mm; }
            set { mm = value; }
        }

        public int YY
        {
            get { return yy; }
            set { yy = value; }
        }

        public Date()
        {
            dd = 1;
            mm = 1;
            yy = 2000;
        }
        
        public Date(int dd, int mm, int yy)
        {
            this.dd = dd;
            this.mm = mm;
            this.yy = yy;
        }
        public Date(int dd, int yy)
        {
            this.dd = dd;
            this.mm = 10;
            this.yy = yy;
        }
        public void ShowDate()
        {
            Console.WriteLine($"{DD}/{MM}/{YY}");
          
        }

        static void Main1(string[] args)
        {
            Date d1 = new Date(10, 12, 2026);
            Console.WriteLine("All parameters: ");
            d1.ShowDate();

            Date d2 = new Date();
            Console.WriteLine("No parameters: ");
            d2.ShowDate();

            Date d3 = new Date(dd:12,yy:2004);
            Console.WriteLine("Object Initializer: ");
            d3.ShowDate();
        }
    }
}
