using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    public int HP = 100;
    public int AT = 10;

    // 함수 인자에 자료형 뿐만 아닌 몬스터 클래스를 넣을 수 있다.
    // Monster _MOnster가 객체화된 녀석을 받았다. 
    public void ATT(Monster _Monster)
    {
        _Monster.HP -= AT;
    }

    public int Test(int _Test)
    {
        _Test = 9999;
        return _Test;
    }
}

class Monster
{
     public int HP = 100;
    public int AT = 10;

    public void ATT(Player _Player)
    {
        // 이때 플레이어의 HP는 얼마일까?
        // 100 - 10 = 90?

        _Player.HP -= AT; 
    }
}

namespace _12Memory02_Reference_
{
    class Program
    {
        static void Main(string[] args)
        { 
            // 값형과 레퍼런스형을 구분할줄 알아야함.
            // 기본자료형을 선언하면 값형.
            // 본인이 만든 클래스를 new 클래스() 해서 만든걸 넣으면
            // 그건 레퍼런스형이다

            // 클래스가 객체화된 녀석은 레퍼런스형이라 하는 자료형이 되고
            // 내가 이 공부를 하며 여태까지 봐왔던 
            // int, bool 같은 녀석은 값형이라 한다.
            // 이 값형과 레퍼런스형은 위치와 사용법이 다르기 때문에 
            // 다르게 동작한다

            // HP 100, ATT 10
            // 이 레퍼런스라고 하는 녀석은 
            // 메모리의 위치를 가리키는 녀석이다.
            // 클래스를 자료형으로 만든 레퍼런스의 역할은 힙 영역에 있는 애를 가리키는것 뿐이다.
            Monster NewMonster = new Monster();
            Player NewPlayer = new Player();

            // 얕은 이해와 제대로된 이해의 차이.
            // 얕은 이해.
            // .은 안에 값을 끌어내고 싶으면 . 누르면 끌어진다.

            // 제대로된 이해
            // 내가 가리키고 있는 위치의 HP를 사용한다 할때
            // Monster.HP라고 씀

            // 내가 이전에 공부한 대로라면 
            // 플레이어가 자신의 공격력으로 몬스터를 떄림
            // 근데 적용이 될까?
            NewMonster.ATT(NewPlayer);
            NewPlayer.ATT(NewMonster); 
            // 어, 잘 적용됨
            // ?!?! 무슨 일이 일어난거지!!

            int Value = 0;
            NewPlayer.Test(Value); // <--- 이 녀석은 값이 안바뀐다

            // 그러면 왜?????
            // Main함수 내에서 클래스로 만든 객체는 주소값의 크기만큼 차지한다.
            // 그리고 객체는 힙영역에서 클래스에서 설계한 크기만큼 존재한다. 
        }
    }
}