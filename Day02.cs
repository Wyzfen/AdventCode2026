using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventCode2025
{
    [TestClass]
    public class Day02
    {
        private static readonly string day = System.Reflection.MethodBase.GetCurrentMethod()!.DeclaringType!.Name.ToLower();
        readonly string values = Utils.FromFile<string>($"{day}.txt").First();

        private readonly string test1 = "roygbv";
        private readonly string test2 = "vbgyor";
        private readonly string test3 = "vvvvvv";
        
        [TestMethod]
        public void Problem1()
        {
            string input = values;
            string order = "roygbv";
            int result = 0;

            int prevIndex = 0;
            int prevColour = 'r';

            foreach (var currentIndex in input.Select(t => order.IndexOf(t)))
            {
                result += CalculateDelta(currentIndex, prevIndex);
                
                prevIndex = currentIndex;
            }

            Assert.AreEqual(result, 3527);            
        }

        [TestMethod]
        public void Problem2()
        {
            string input = values;
            string order = "roygbv";

            int result = 0;
            int previousIndex = 0;
            
            for(var i = 0; i < order.Length; i++)
            {
                var index = (order.Length - i)%order.Length;
                var count = input.Count(c => c == order[index]);
                if (count == 0) continue;
                
                result += CalculateDelta(index, previousIndex);
                result += (count - 1) * 6;
                
                previousIndex = index;
            }

            Assert.AreEqual(result, 5851);
        }
        
        private static int CalculateDelta(int currentIndex, int prevIndex)
        {
            var delta = (currentIndex - prevIndex + 6)%6; // relative to current index
            delta = 6 - ((6 - delta) % 6);
            return delta;
        }


    }
}
