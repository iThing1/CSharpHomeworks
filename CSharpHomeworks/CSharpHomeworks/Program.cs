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
        static void QuickSort(int[] sortTestArray, int left, int right)
        {
            if (left < right)
            {
                // 피벗의 최종 위치를 받는 변수
                int pivotIndex = Partition(sortTestArray, left, right);

                // 피벗을 제외한 두 그룹을 각각 재귀적으로 정렬
                QuickSort(sortTestArray, left, pivotIndex - 1);
                QuickSort(sortTestArray, pivotIndex + 1, right);
            }
        }

        static int Partition(int[] sortTestArray, int left, int right)
        {
            int pivot = sortTestArray[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                if (sortTestArray[j] <= pivot)
                {
                    i++;
                    Swap(sortTestArray, i, j);
                }
            }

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
