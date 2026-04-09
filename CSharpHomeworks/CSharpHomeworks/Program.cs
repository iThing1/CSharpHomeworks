namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };
            // 1. 버블 정렬
            // 인접 데이터를 비교하여 정렬
            for (int i = 0; i < sortTestArray.Count(); i ++)
            {
                if ((i + 1) == sortTestArray.Count()) break;

                int num1 = sortTestArray[i];
                int num2 = sortTestArray[i + 1];
                if (num1 > num2)
                {
                    sortTestArray[i] = num2;
                    sortTestArray[i + 1] = num1;
                }
            }

            foreach(var num in sortTestArray)
            {
                Console.WriteLine(num);
            }
        }
    }
}
