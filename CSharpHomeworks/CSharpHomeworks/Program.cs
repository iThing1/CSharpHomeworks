namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };
            // 3. 삽입 정렬
            // 앞 데이터와 비교, 자신보다 적은 값 찾을 때까지 뒤로 밀어냄
            for (int i = 1; i < sortTestArray.Length; i++)
            {
                int key = sortTestArray[i];
                int j = i - 1;

                while (j >= 0 && sortTestArray[j] > key)
                {
                    sortTestArray[j + 1] = sortTestArray[j];
                    j--;
                }
                // 멈춘 지점의 바로 다음 칸에 삽입
                sortTestArray[j + 1] = key;
            }

            foreach (var num in sortTestArray)
            {
                Console.WriteLine(num);
            }

        }
    }
}
