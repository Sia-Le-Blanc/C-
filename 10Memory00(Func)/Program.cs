using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 메모리를 알아야 하는 이유
// 메모리는 사실 c#을 배워야 하기 때문에 알아야 하는 것이 아닌,
// 모든 프로그램의 근간이 되는 지식 이론이기 때문.
// 이 말은 무슨 말이냐?
// 모든 프로그램은 공짜는 없다. 
// 메모리를 지불한다
// 메모리 구조를 안다는 것은 코드의 동작 원리를 아는 것과 같다

class Player
{
    int HP;
    int ATT;

    // 함수의 인자값은 지역변수이다.
    // int _Dmg의 특징
    // 함수가 끝나면 사라진다.
    public void Damage(int _Dmg)
    {

    }

} // 위와같이 써놓은 클래스, 함수, 상수 등은 모두 메모리의 코드 영역에 올라감

class Program
{
    // 이 Main을 메인 함수라고 함
    // static을 빼면 함수의 모양을 가지고 있고
    // 함수이다.
    // 이곳을 시작이라고 잡은 함수
    // c#의 규칙 : Main이라는 이름의 함수에서부터 시작한다. 
    // 함수의 실행조차 공짜가 없다.

    static void Main()
    {
        // 객체를 만들었다.
        // 객체를 만들었다는 것은 메모리를 지불했다.
        // 좀더 근본적인 것은, 단 하나도 공짜가 없다.

        // 얘도 함수임
        // 근데, 함수는 메모리화 되지 않음
        Console.WriteLine("안녕~");

        // 얘도 객체가 생성되며 어딘가에 메모리를 차지하게 됨
        // (이녀석은 일단 스택에 있다는 것 까지만 이해 하자)
        Player NewPlayer = new Player();

        // 얘도 존재만으로 Main함수에서 메모리를 차지함
        // 지역변수 + a 로 메모리 크기가 계산 되는데,
        // 최소한 지역변수를 다 포함할 수 있을 만큼의 메모리가 준비되어 있어야한다.
        // 4바이트라는 크기의 0이라는 값
        // int Value = 0;

        // 함수는 메모리상의 스텍 영역에 올라감
        // 실행될 때 스택에서 메모리 공간을 이용하다
        NewPlayer.Damage(10);
        // 함수가 끝나면 그 공간을 다시 내놓음

    }
}