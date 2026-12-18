using System.Collections.Generic;
using UnityEngine;

public class PlayerSystem : MonoBehaviour
{

    public float InvincibleCount;
    public float InvincibleInterval = 0.25f;



    public static int FinalAttackPow()
    {
        float CalcPow = PlayerStatus.PlayerAttack;

        if (PlayerStatus.HornAttack)
        {
            CalcPow += PlayerStatus.FinalHornAttackPow;
            if (PlayerStatus.fastHorn)
            {
                CalcPow *= 2;
            }
            if (PlayerStatus.fastRote)
            {
                CalcPow *= 2;
            }
        }
        if (PlayerStatus.BeamAttack)
        {
            CalcPow += PlayerStatus.FinalBeamAttackPow;
            CalcPow *= BeamLevelMag();
        }


        return (int)CalcPow;
    }

    public static float BeamLevelMag()
    {
        float beamPow = 0;


        switch (PlayerStatus.BeamLevel)
        {
            case 0:
                beamPow = 0.25f;
                break;
            case 1:
                beamPow = 1.0f;
                break;
            case 2:
                beamPow = 2.5f;
                break;
            case 3:
                beamPow = 5.0f;
                break;
            case 4:
                beamPow = 10.0f;
                break;
        }
        return beamPow;
    }

    public static int NeedEXPCulc()
    {
        return (int)(PlayerStatus.NeedEXP * (PlayerStatus.PlayerLevel));
    }

    public static void CheckEXP()
    {
        if (PlayerStatus.GetEXP >= PlayerSystem.NeedEXPCulc())
        {
            PlayerStatus.GetEXP -= PlayerSystem.NeedEXPCulc();
            PlayerSystem.LevelUP();
        }
    }

    public static void LevelUP()
    {
        PlayerStatus.NeedEXP++;
        PlayerStatus.PlayerLevel++;
        PlayerStatus.MaxHP += 10;
        PlayerStatus.HP = PlayerStatus.MaxHP;
        PlayerStatus.MaxSP += 5;
        PlayerStatus.SP = PlayerStatus.MaxSP;
        PlayerStatus.BeamAttackPow += 2;
        PlayerStatus.HornAttackPow += 2;
        PlayerStatus.Defense += 1;
        PlayerStatus.HoldSkillPoint += 2;
        PlayerStatus.FinalStatus();
    }

    public static void TimeFullnessDecrease()
    {
        if (PlayerStatus.Fullness != 0)
            PlayerStatus.Fullness -= Time.deltaTime / PlayerStatus.FullnessDecreaseNum;
        if(PlayerStatus.Fullness < 0)
        {
            PlayerStatus.Fullness = 0;
        }
    }
    public static void SkillFullnessDecrease()
    {
        if (PlayerStatus.BeforeUsingSP > PlayerStatus.SP)
        {
            PlayerStatus.Fullness -= (PlayerStatus.BeforeUsingSP - PlayerStatus.SP) / 20;
            PlayerStatus.BeforeUsingSP = PlayerStatus.SP;
        }
        else
        {
            PlayerStatus.BeforeUsingSP = PlayerStatus.SP;
        }
    }
    public static void BeamFullnessDecrease(int num)
    {
        float num2 = num;
        if(num2 > PlayerStatus.Fullness)
        {
            num2 = PlayerStatus.Fullness;
        }
        PlayerStatus.Fullness -= num2;
    }

    public static void PlayerRecovery()
    {
        if(PlayerStatus.Fullness != 0)
        PlayerStatus.HP += Time.deltaTime * 10;
        if (PlayerStatus.HP > PlayerStatus.FinalMaxHP)
        {
            PlayerStatus.HP = PlayerStatus.FinalMaxHP;
        }
    }

    public static void HitInvincible()
    {
        if(PlayerStatus.HitInvincibleCount > 0)
        {
            if (!PlayerStatus.Invincible)
            {
                PlayerStatus.Invincible = true;
                FindObjectOfType<PlayerController>().BodyInvincibleStart();
            }
            PlayerStatus.HitInvincibleCount -= Time.deltaTime;
        }
        else
        {

        }
    }

    public static void LowestFallSpeed()
    {
        if(PlayerStatus.rb.linearVelocity.y < -50)
        {
            PlayerStatus.rb.linearVelocity = new Vector3(PlayerStatus.rb.linearVelocity.x, -50);
        }
    }
    public static void Fullness()
    {
        if(PlayerStatus.Fullness >= 80)
        {
            PlayerStatus.HP += Time.deltaTime * PlayerStatus.FinalMaxHP / 50;
            if(PlayerStatus.HP >= PlayerStatus.FinalMaxHP)
            {
                PlayerStatus.HP = PlayerStatus.FinalMaxHP;
            }
            PlayerStatus.FullnessBonus = 1.2f;
        }
       else if (PlayerStatus.Fullness >= 30)
        {
            PlayerStatus.FullnessBonus = 1f;
        }else if(PlayerStatus.Fullness > 0)
        {
            PlayerStatus.FullnessBonus = 0.8f;
        }
        else
        {
            PlayerStatus.FullnessBonus = 0.6f;
            PlayerStatus.HP -= Time.deltaTime * 5;
        }
    }

    public static float FinelSpeed()
    {
        float speed = 0;

        speed += PlayerStatus.FinalMoveSpeed;
        speed *= PlayerStatus.FullnessBonus;


        return speed;
    }

}
