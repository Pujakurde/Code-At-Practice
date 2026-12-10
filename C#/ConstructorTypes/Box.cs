using System;
using System.Collections.Generic;
using System.Text;

namespace Date
{
    internal class Box
    {
        private int l, w, h;

        
        public Box()
        {
            l = 1;
            w = 1;
            h = 1;
        }
        public Box(int length, int width, int height)
        {
            this.l = length;
            this.w = width;
            this.h = height;
        }
       
        public Box(Box b)
        {
            this.l = b.l;
            this.w = b.w;
            this.h = b.h;
        }
        public void Volume()
        {
            Console.WriteLine(l* w * h);
        }

        static void Main(string[] args)
        {
            Box b1 = new Box(10, 20, 30);
            Console.WriteLine("Volume of Box 1: ");
            b1.Volume();

            Box b2 = new Box();
            Console.WriteLine("Volume of Box 2: ");
            b2.Volume();


        }

    }
}
