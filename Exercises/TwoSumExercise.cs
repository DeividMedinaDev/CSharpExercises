public class TwoSumExercise : IExercise
{
    public string Name  => "TwoSum";
    
    public string Level => "Easy";

    public void Execute()
    {
        TwoSum([1, 5, 6, 9], 14);
    }

    public int[] TwoSum(int[] nums,int target)
    {
        Console.WriteLine($"Input array [{string.Join(", ", nums)}] - Target {target.ToString()}");
        
        Dictionary<int, int> numMap = new Dictionary<int, int>();
        int[] outputMap;

        for (int i = 0; i < nums.Length; i++)
        {
            int complemet = target - nums[i];

            if (numMap.ContainsKey(complemet))
            {
                outputMap = new int[]{ numMap[complemet], i };
                Console.WriteLine($"Output: Postions[{string.Join(", ",outputMap)}]"+$", Values Sum {nums[outputMap[0]]} + {nums[outputMap[1]]}" );
                return outputMap;
            }

            if (!numMap.ContainsKey(nums[i]))
                numMap.Add(nums[i], i);
        }

        return new int[0];
    }
}
