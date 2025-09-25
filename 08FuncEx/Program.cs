using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Player
{
    // 접근제한 지정자를 입력하지 않으면
    // 디폴트로 private
    // private이 일반적이기 때문이다.
    // 속성들은 외부에서 접근하지 못하는게 일반적으로 좋다.

    // 공격력은 공격력 그 자체만으로 의미가 있지만
    // 그 의미가 명확해지지 않는다.
    // 공격력이 증가한다?
    private int LV = 1;
    private int AT = 10;
    private int HP = 100;

    // 플레이어의 레벨이 얼마인지 알고싶다.
    // 인자 값이 아니고.
    // 리턴값을 사용해 보겠습니다.
    // 리턴값이란 객체가 자신의 상태를 외부에 알려주는 용도로 사용한다.
    // 외부에 알려줘야 하기 때문에,
    // 알려주는 순간 함수가 끝나게 된다.
    // 이 return 이라는 문장을 사용하면
    // 얼마나 많은 코드가 return 아래에 있든 함수가 종료됨
    public int GetLv()
    {
        return LV;
    }


    // 상태라는건 맴버변수
    // 어떤 상태가 변화하는 순간.
    // 각각 증가시키거나
    public void LVUP()
    {
        AT = AT + 100;
        HP = HP + 1000;
    }

    public int GetAT()
    {
        return AT;
    }
    public void SetHP(int _HP)
    {
        // 내가 HP가 0이 되는 순간만 체크할수도 있고
        // 내가 100이 되는 순간도 체크 할 수 있고
        // 무엇보다 디버깅이 가능하다
        HP = _HP;
    }

    // 함수는 보통 선언과
    // 내용으로 나뉘게 되는데.

    // void[리턴값] Func[이름 혹은 식별자] ()[인자값]
    public void Func(int _Number)
    {

    }

    // 함수란 보통 클래스 외부와의 소통을 위해서 만든다.
    // Damage는 맞는다라는 뜻
    // (int _Dmg)를 넣는다는 것은
    // 외부에서 한개의 int 값을 넣어서
    // 플레이어에게 전달해 주겠다.

    public void Damage1(int _Dmg)
    {
        HP = HP - _Dmg;
    }

    // 인자값은 한개가 될 수도 두개가 될 수도 100개 이상도 될 수 있다.
    public void Damage2(int _Dmg, int _SubBmg)
    {
        HP = HP - _Dmg;
        HP = HP - _SubBmg;
    }

    // 맅ㄴ값은 자신이 리턴해주려는 자료형과
    // 동일한 자료형 이어야 한다. 
    public int DamageToHPReturn(int _Dmg)
    {
        HP = HP - _Dmg;
        return HP;
    }

} // 플레이어가 어떤 사양과 내용을 가졌다.
// 아직 만든건 아니다


namespace _08FuncEx
{
    class Program
    {
        static void Main(string[] args)
        {
            Player NewPlayer = new Player();
            NewPlayer.LVUP();

            NewPlayer.SetHP(1000);

            // 이런식으로 외부의 값을 받아서
            // 객체가 내부의 상태를 변화시키기 이해서
            // 함수를 선언하는 경우가 많다.
            NewPlayer.Damage1(10);
            NewPlayer.Damage1(20);
            NewPlayer.Damage2(10, 20);

            Console.WriteLine(NewPlayer.GetLv());
            Console.WriteLine("Player AT: " + NewPlayer.GetAT());
            Console.WriteLine(NewPlayer.DamageToHPReturn(50));

        }
    }
}