namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };

            foreach (var num in sortTestArray)
            {
                Console.WriteLine(num);
            }

        }

        static int Partition(int[] sortTestArray, int left, int right)
        {
            int pivot = sortTestArray[right]; // 맨 오른쪽 값: pivot
            int i = left - 1; // '작은 값 구역'의 끝

            for (int j = left; j < right; j++)
            {
                // 현재 검사하는 값과 피벗과의 비교
                if (sortTestArray[j] <= pivot)
                {
                    i++; // 작은 구역 한 칸 추가
                    Swap(sortTestArray, i, j); // 그 자리에 현재 값을 넣음
                }
            }

            // 피벗 위치를 이동(작은 칸 바로 다음)
            Swap(sortTestArray, i + 1, right);
            return i + 1;
        }

        static void Swap(int[] sortTestArray, int a, int b)
        {
            int temp = sortTestArray[a];
            sortTestArray[a] = sortTestArray[b];
            sortTestArray[b] = temp;
        }
    }
}
