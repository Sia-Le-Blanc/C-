using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    // 맴버변수 -> 클래스 내부에 있다고 해서 내부변수이다
    int Att;
    int Hp;

    void Fight()
    {
        // 선언되는 순간 지역변수늩 메모리화 되고
        // int Damage = 0;
        Console.WriteLine("플레이어가 싸운다.");
    }
}// 게임에 사용하기 위해 여기까지 설계했다.

namespace _06LocalVar
{
    // c#은 고지식한 객체지향언어이다
    // 클래스밖에 모르는 바보!
    // 프로그램의 시작 조차도
    // 클래스 안에 묶어놔야 한다

    // 예전의 C#은 "고지식한 객체지향 언어"라는 평가를 받았다
    // 프로그램의 시작(Main)조차 반드시 클래스 안에 넣어야 했기 때문!
    // 하지만 지금은 top-level statements, record, pattern matching 등
    // 더 이상 "클래스밖에 모르는 바보"가 아니라
    // 객체지향 + 함수형 + 스크립트 스타일까지 아우르는 현대적인 언어가 되었다
    class Program
    {
        // 시작용 함수가 있는 것이고
        static void Main(string[] args)
        {
            // 클래스 안에 있르면 맴버변수
            // 함수 안에 있는 변수를 지역변수라고 합니다.
            // 지역변수 규칙 1
            // {
            //.  내부에서만 사용 가능
            // }
            // int Att = 0;
            // Att = 50;

            // 객체화라 하는 괭장히 중요한 작업
            // 클래스가 뭐라고 공부 했지??
            // 설계도. 
            // Player의 설계도대로 Player를 만든는데, 
            // 그 이름을 NewPlayer라고 해라.
            Player NewPlayer1 = new Player();
            Player NewPlayer2 = new Player();

            // Console.WriteLine("지역변수를 공부해 봅시다.");
        }
    }
}