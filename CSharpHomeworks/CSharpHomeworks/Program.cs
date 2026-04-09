namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };
            // 1. 버블 정렬
            // 인접 데이터를 비교하여 정렬
            bool isSwapped;
            for (int i = 0; i < sortTestArray.Count() - 1; i++)
            {
                isSwapped = false;
                for (int j = 0; j < sortTestArray.Count() - 1 - i; j++)
                {
                    int num1 = sortTestArray[j];
                    int num2 = sortTestArray[j + 1];
                    if (num1 > num2)
                    {
                        sortTestArray[j] = num2;
                        sortTestArray[j + 1] = num1;
                        isSwapped = true;
                    }
                }

                if (isSwapped == false) break;
            }             

            foreach(var num in sortTestArray)
            {
                Console.WriteLine(num);
            }
        }
    }
}
