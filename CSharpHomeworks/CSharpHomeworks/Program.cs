namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 5. 병합 정렬
            // 나누고, 정렬하고, 합치기
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 };

            MergeSort(sortTestArray, 0, sortTestArray.Length - 1);

            foreach (var num in sortTestArray)
            {
                Console.WriteLine(num);
            }

        }

        static void Merge(int[] sortTestArray, int left, int mid, int right)
        {
            int[] temp = new int[right - left + 1];
            int i = left;
            int j = mid + 1;
            int k = 0;

            while (i <= mid && j <= right)
            {
                if (sortTestArray[i] <= sortTestArray[j])
                    temp[k++] = sortTestArray[i++];
                else
                    temp[k++] = sortTestArray[j++];
            }

            while (i <= mid) temp[k++] = sortTestArray[i++];
            while (j <= right) temp[k++] = sortTestArray[j++];

            for (i = 0; i < temp.Length; i++)
                sortTestArray[left + i] = temp[i];
        }

        static void MergeSort(int[] sortTestArray, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;

                MergeSort(sortTestArray, left, mid);
                MergeSort(sortTestArray, mid + 1, right);

                Merge(sortTestArray, left, mid, right);
            }
        }
    }
}
