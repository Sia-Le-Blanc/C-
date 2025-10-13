using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    int AT;
    int HP;

    public void Test(int _Dmg)
    {
        // 이 안에서 벌어지는 일은
        // 이 안에서의 일일 뿐이다.
        _Dmg = 1000;
    }

    public int Test2(int _Dmg)
    {
        _Dmg = 1000;
        return _Dmg;
    }
}

namespace _11Memroy01_Value_
{
    class Program
    {
        static void Main(string[] args)
        {
            Player NewPlayer = new Player();
            
            
            // 함수의 인자값
            int Value = 0;
            NewPlayer.Test(Value);

            // 이 값은 얼마가 될까요?
            // 0 or 1000??
            // 메모리를 알면 답을 안다! -> 0이 나오는게 정답!
            // 데이터의 흐름을 알아보자.
            // 이걸 이해 하려면
            // 값과 위치에 대해서 이해 해야함
            Console.WriteLine(Value);

            // 그러면 Value가 1000이 되도록 바꾸고싶다면 어떻게 해야하는가?
            // 아해와같이 return을 주는 함수를 이용하고 값으로 받으면 됨. 
            // 값형의 처리라고 함
            Value = NewPlayer.Test2(Value);

        }
    }
}