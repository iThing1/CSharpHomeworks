namespace CSharpHomeworks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 5. 병합 정렬
            // 나누고, 정렬하고, 합치기
            int[] sortTestArray = { 10, 1, 2, 15, 6, 8, 12, 76, 7, 21, 4 }; 

            foreach (var num in sortTestArray)
            {
                Console.WriteLine(num);
            }

        }

        void Merge(int[] sortTestArray, int left, int mid, int right)
        {
            int[] temp = new int[right - left + 1]; // 임시 저장
            int i = left;         // 왼쪽 배열 시작점
            int j = mid + 1;   // 오른쪽 배열 시작점
            int k = 0;           // 임시 배열의 인덱스

            // 양쪽 배열에 데이터가 남아있는 동안 비교해서 작은 쪽을 먼저 담음
            while (i <= mid && j <= right)
            {
                if (sortTestArray[i] <= sortTestArray[j])
                    temp[k++] = sortTestArray[i++];
                else
                    temp[k++] = sortTestArray[j++];
            }

            // 한쪽 배열이 먼저 끝나면 남은 데이터들을 몽땅 털어 넣음
            while (i <= mid) temp[k++] = sortTestArray[i++];
            while (j <= right) temp[k++] = sortTestArray[j++];

            // 임시 배열에 정렬된 데이터를 원본 배열에 다시 복사
            for (i = 0; i < temp.Length; i++)
                sortTestArray[left + i] = temp[i];
        }
    }
}
