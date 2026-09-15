namespace _0915_문자열_다루기_기본
{
    internal class Program
    {
        /*문제 설명
        문자열 s의 길이가 4 혹은 6이고, 숫자로만 구성돼있는지 확인해주는 함수, solution을 완성하세요.
        예를 들어 s가 "a234"이면 False를 리턴하고 "1234"라면 True를 리턴하면 됩니다.

        제한 사항
        s는 길이 1 이상, 길이 8 이하인 문자열입니다.
        s는 영문 알파벳 대소문자 또는 0부터 9까지 숫자로 이루어져 있습니다.
         */

        static void Main(string[] args)
        {
            string s = "a234";
            string a = "1234";
            string b = "23456";

            Console.WriteLine(solution(s));
            Console.WriteLine(solution(a));
            Console.WriteLine(solution(b));
        }

        public static bool solution(string s)
        {
            if (s.Length != 4 && s.Length != 6) return false;

            bool answer = s.Any(char.IsLetter);

            return !answer;
        }
    }
}
