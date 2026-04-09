namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };
            // 3. 삽입 정렬
            // 앞 데이터와 비교, 자신보다 적은 값 찾을 때까지 뒤로 밀어냄
            int key = sortTestArray[1];
            int i = 0;

            if (sortTestArray[i] > key)
            {
                sortTestArray[i + 1] = sortTestArray[i];
                i--;    // 더 앞을 검사
            }

        }
    }
}
