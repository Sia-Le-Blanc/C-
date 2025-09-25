using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// Remind
// 객체지향 프로그래밍에서는
// 가장 처음으로 해야할 일이
// 내가 Rpg 뭘 만들고 싶다.
// 그러기 위해 클래스를 선언한다.
// class Dragon
// {
//      int At;
//      int HP;
//      void Damage()
//      {
//          hp = hp - 10
//      }
// }

class Player
{ // -> 클래스의 내부

    // 객체지향의 캡슐화 은닉화를 대표하는 문법
    // 접근제한 지정자입니다.

    // 이렇게 세가지 접근제한 지정자가 존재한다. 
    public int Hp; // 외부에도 공개
    protected int Att; // 자식에게만 공개
    private int Def; // 내부에만 공개

    public void Fight()
    {
        Console.WriteLine("싸운다.");
    }
} // -> 클래스의 끝

// -> 클래스의 외부

namespace _07ClassAccess
{
    class Program
    {
        static void Main(string[] args)
        {
            Player NewPlayer = new Player();

            // 만들어진 객체의 내용을 사용하기 위해서는
            // 객체의 이름.을 사용한다.
            // 접근제한 지정자라는 문법을 사용하지 않아서 
            // 외부에 공개하지 않기로 했다.

            // 클래스를 설계할 때는 다음과 같은 말도 있다.
            // " 잘못쓰기도 힘들게 만들어놔라 "

            NewPlayer.Hp = 0;
            NewPlayer.Fight();
        }
    }
}