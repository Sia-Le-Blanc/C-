using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 행동에 대해 생각해보자..
// 지형에서 움직인다, 몬스터를 공격한다, NPC와 대화한다, 스킬을 사용한다.

class Player
{
    // 명사만으로는 부족해..
    int ATT;
    int HP;

    // 행동으로 나타나게 된다
    // 위의 행동을 나타내는 것이 함수라고 합니다.
    // 다영한 방법으로 함수를 선언할 수 있지만


    /*리턴값*/
    void /*리턴값*/Move/*인자값*/()
    { // <-- 함수의 시작

    } // <-- 함수의 끝

    void Fight()
    {

    }

    void SkillUse()
    {

    }
}

// RPG를 만든다 -> 프로젝트 만든다
// 주인공을 만든다 -> 클래스
// 주인공이 공격력이 있다 -> 맴버변수
// 주인공이 공격력으로 때린다 -> 맴버함수