using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    int HP = 100;
    void Damage(int _HP)
    {
        HP = HP - _HP;
    }

    bool ReturnTrue()
    {
        return true;
    }

    public int Plus(int Left, int Right)
    {
        return Left + Right;
    }
}

namespace _09Operator
{
    class Program
    {
        static void Main(string[] args)
        {
            Player NewPlayer = new Player();


            int Result = 0;
            int Left = 7;
            int Right = 3;

            // = 대입연산자.
            // 함수에서 리턴된 값이나
            // 혹은 연산된 값을
            // 리터럴 값일때도 있다.
            // 그 값을 받을 수 있는 변수에 넣어줘라.

            // 산술연산자.
            // 리턴값이라는 것은
            // 외부에 연산값이나 객체 상태값 등을
            // 끝나고 나면 외부에 반환하는 것을 말하고
            // 이련식으로 = 연산자가 있다면
            // 오른쪽부터 실행된다.
            // 연산자의 우선순위라고 하는데,
            // 산술연산자에는 */% 가 먼저 되고
            // + - 가 된다
            // () 연산자는 연산자의 실행 순서를
            // 내가 지정해줄 수 있게 해준다.
            Result = NewPlayer.Plus(Left, Right); // 더하기
            Result = Left - Right; // 빼기
            Result = Left * Right; // 곱하기
            Result = Left / Right; // 나누기
            Result = Left % Right; // 나머지

            // 이런식으로
            // 산술 연산을 할 수 있고
            // 한가지 주의할 점은
            // 나누기와 나머지는 0을 넣으면 안됨
            // 10 / 0은 수학에서 불가능하다
            // 컴퓨터에는 제로디비전이라고 해서 아예 오류가 나버린다.
            // 프로그램이 실행도중 터질 정도의 오류이므로
            // 주의해야한다. 


            // 비교연산자
            // 비교연산자는 논리형으로 리턴이 되는데.
            // 논리형은 bool 이라는 자료형이 있다.
            // 정수를 넣어줄 수 있는데.
            // int NUmber = -36778921;

            // 100 200 <- 정수형 상수
            // 정수로 표현되는 상수이다.
            // bool은 참과 거짓이 있게 되는데
            // 참과 거짓이 상수화 된것이
            // true와 flase 라는 말이다.
            bool BResult = true;
            BResult = false;

            // 이런식으로 참과 거짓을 통해서
            // 조건문에서 정말 유용하게 이용하게 된다.
            BResult = Left > Right;  // Left가 Right보다 큰가? 참이라면 true, 거짓이면 flase를 return한다
            BResult = Left < Right;  // Left가 Right보다 작은가?
            BResult = Left >= Right; // Left가 Right보다 큰거나 같은가?
            BResult = Left <= Right; // Left가 Right보다 작거나 같은가?
            BResult = Left == Right; // Left가 Right와 같은가?
            BResult = Left != Right; // Left가 Right와 다른가?

            // bool 논리 연산자
            // bool 논리 연산자는
            // 참과 거짓을 연산하는 연산자./
            // 둘다 맞다면
            // 둘다 틀리다면
            // 둘이 같다면
            BResult = !true;         // true면 false 
            BResult = !false;         // false면 true

            // 둘다 true 일때만 true
            // 연속되어 있을 때 그중 단 1개라고 false이먄 false다.
            BResult = true && false; // AND

            // 하나라도 true가 있다면 true
            BResult = true || false; // OR

            // 양쪽이 서로 다르면 true, 양쪽이 서로 다르면 false
            BResult = true ^ false;  // XOR


            // 축약 연산자.
            Result = 0;
            // 산술연산자를 이렇게 축약해 쓸 수 있다.
            Result += 10;
            Result -= 10;
            Result /= 10;
            Result *= 10;

        }
    }
}