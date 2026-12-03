using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AdventCode2025
{
    [TestClass]
    public class Day03
    {
        private static readonly string day = System.Reflection.MethodBase.GetCurrentMethod()!.DeclaringType!.Name.ToLower();
        readonly string [] values = Utils.FromFile<string>($"{day}.txt").ToArray();

        [TestMethod]
        public void Problem1()
        {           
            int result = 0;

            for (int y = 0; y < values.Length - 1; y++)
            {
                for (int x = 0; x < values[y].Length - 1; x++)
                {
                    if (values[y][x] != '#') continue;
                    
                    var length = Math.Min(values[y].Length - x, values.Length - y);
                    for (int i = 1; i < length; i++)
                    {
                        if (values[y][x + i] == '#' 
                            && values[y + i][x] == '#' 
                            && values[y + i][x + i] == '#')
                            result++;
                    }
                }
            }

            Assert.AreEqual(result, 273);            
        }

        [TestMethod]
        public void Problem2()
        {
            int result = 0;
            
            for (int y = 0; y < values.Length - 1; y++)
            {
                for (int x = 0; x < values[y].Length - 1; x++)
                {
                    if (values[y][x] != '#') continue;
                    
                    var length = Math.Min(values[y].Length - x, values.Length - y);
                    for (int i = 1; i < length; i++)
                    {
                        int maxRotation = Math.Min(x, values.Length - 1 - y - i); // x - r >= 0 && y + i + r < length
                        for (int r = 0; r <= maxRotation; r++)
                        {
                            if (values[y + r][x + i] == '#' 
                                && values[y + i][x - r] == '#' 
                                && values[y + i + r][x + i - r] == '#')
                                result++;
                        }
                    }
                }
            }

            Assert.AreEqual(result, 972);
        }
    }
}
