using System.Collections;

namespace AdventCode2025
{
    [TestClass]
    public class Day01
    {
        private static readonly string day = System.Reflection.MethodBase.GetCurrentMethod()!.DeclaringType!.Name.ToLower();
        static readonly IEnumerable<int> values = Utils.FromFile<int>($"{day}.txt");

        IList<(int Key, int Count)> input = values.GroupBy(a => a)
            .Select(group => (group.Key, Count:group.Count()))
            .OrderByDescending(a => a.Count)
            .ToList();
        
        [TestMethod]
        public void Problem1()
        {
            
            var result = input.Take(3)
                        .Aggregate(1L, (a, value) => a * value.Key); 
            Assert.AreEqual(result, 147517440);            
        }

        [TestMethod]
        public void Problem2()
        {
            var result = input.TakeLast(3)
                .Aggregate(1L, (a, value) => a * value.Key); 
            Assert.AreEqual(result, 333520242);
        }
    }
}
