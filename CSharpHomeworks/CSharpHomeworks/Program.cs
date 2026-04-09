namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };
            // 2. 선택 정렬
            // 최소값을 찾아 순서대로 정렬
            int minIdx = 0;
            for (int i = 1; i < sortTestArray.Length; i++)
            {
                if (sortTestArray[i] < sortTestArray[minIdx])
                {
                    minIdx = j;
                }
            }

            foreach (var num in sortTestArray)
            {
                Console.WriteLine(num);
            }    
        }
    }
}
