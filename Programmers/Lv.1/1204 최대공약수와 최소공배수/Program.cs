namespace _1204_최대공약수와_최소공배수
{
    /*
     * 문제 설명
        두 수를 입력받아 두 수의 최대공약수와 최소공배수를 반환하는 함수, solution을 완성해 보세요.
    배열의 맨 앞에 최대공약수, 그다음 최소공배수를 넣어 반환하면 됩니다.
    예를 들어 두 수 3, 12의 최대공약수는 3, 최소공배수는 12이므로 solution(3, 12)는 [3, 12]를 반환해야 합니다.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public int[] solution(int n, int m)
        {
            int[] answer = new int[2];
            long multiple = (long)m * n;
            int factor = 1;

            for (int i = Math.Min(n, m);  i >= 1 ; i--)
            {
                if(n % i == 0 && m % i == 0)
                {
                    factor *= i;
                    n /= i;
                    m /= i;
                    continue;
                }
            }

            answer[1] = factor * m * n;
            answer[0] = (int)(multiple / answer[1]);

            return answer;
        }
    }
}

/*
1. 수로 n과 m을 나눈다 n과 m중에 작은 수로 시작해서 내려오거나)
2. 나머지에 따라서 다르게 진행
2-1. 둘다 나머지가 0이라면? 나눠지는 수
    둘다 나눈 새로운 n,m을 구하고 다시 1로 돌아간다

2-2. 나머지가 0이 되는게 없다. (내려온다면 1에서 멈췄다면)
     그 둘이 곱하면 최소공배수
 */
