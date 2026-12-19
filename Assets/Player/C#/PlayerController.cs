using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    public List<MeshRenderer> Body;

   

    private Vector2 moveInput = Vector2.zero; //Å@à⁄ìÆ
    public static float PropellerUpPow;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction attackAction;

    private bool KeyMove;


    private bool IsPush;

    private bool MoveStart;

    private float DashCount;
    private float SetDashTime = 0.025f;

    private bool Dash = false;

    private bool PropellerCharge;
    private float PropellerChargeCount;
    private float PropellerChargeTime = 0.5f;



    void Start()
    {
        PlayerStatus.RespawnPos = transform.position;
        PlayerStatus.rb = GetComponent<Rigidbody>();

        GameManager.FirstPlayer();
    }

    // Update is called once per frame
    void Update()
    {

        PlayerSystem.CheckEXP();
        PlayerSystem.HitInvincible();
        PlayerSystem.LowestFallSpeed();
        PlayerSystem.Fullness();
        if (PlayerStatus.RecoilCount > 0)
        {
            PlayerStatus.RecoilCount -= Time.deltaTime;
            return;
        }

        if (Mathf.Abs(PlayerStatus.rb.linearVelocity.y) >= 0.1f)
        {
            PlayerStatus.IsGround = false;
        }

        Vector3 move = new Vector3(moveInput.x, PropellerUpPow, moveInput.y) * PlayerSystem.FinelSpeed() * Time.deltaTime;
        if (Dash)
        {
            move *= PlayerStatus.DashSpeed;
        }

        if (GameManager.Tutoreal)
        {
            if (Tutoreal.TutorealNum == 0 && move.magnitude != 0)
            {
                Tutoreal.TutorealCount[0] += Time.deltaTime;
            }
            if (Dash && Tutoreal.TutorealNum == 1)
            {
                Tutoreal.TutorealCount[1] += Time.deltaTime;
            }
        }

        var move2 = transform.position + CameraMove.CameraDirectionY * move;

        transform.position = move2;

        Vector3 direction = CameraMove.CameraDirectionY * new Vector3(moveInput.x, 0f, moveInput.y);
        if (PlayerStatus.MoveRollXStop && PlayerStatus.MoveRollZLStop && PlayerStatus.MoveRollZRStop && !PlayerSkill.LookOn && direction.magnitude != 0)
            PlayerStatus.PlayerRote = Quaternion.LookRotation(direction).eulerAngles;

        if (PlayerStatus.rb.useGravity && PropellerUpPow > 0)
        {
            PropellerUpPow -= Time.deltaTime * 20;
        }

        SPRecovery();

    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.ReadValue<Vector2>().magnitude <= 0.1f && !KeyMove)
        {
            DashCount = 0;
            Dash = false;
            MoveStart = false;
            moveInput = Vector2.zero;
            return;
        }
        KeyMove = false;
        if (SetDashTime > DashCount)
        {
            if (context.ReadValue<Vector2>().magnitude >= 1f)
            {
                Dash = true;
            }
            DashCount += Time.deltaTime;
        }

        moveInput = context.ReadValue<Vector2>();



    }
    public void OnDashKey(InputAction.CallbackContext context)
    {

        if (context.started)
        {
            Dash = true;
        }
        if (context.canceled)
        {
            Dash = false;
        }
    }

    public void OnKeyMove(InputAction.CallbackContext context)
    {
        KeyMove = true;
        moveInput = context.ReadValue<Vector2>();

        if (context.canceled)
        {
            if (context.ReadValue<Vector2>().magnitude <= 0.1f)
            {
                MoveStart = false;
                moveInput = Vector2.zero;
            }
            return;
        }

    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (GameManager.CoolDown > 0)
        {
            PropellerChargeCount = 0;
            return;
        }
        if (context.started)
            PropellerChargeCount = Time.time;

        if (context.canceled)
        {
            if (PlayerStatus.IsGround)
            {
                if (Time.time - PropellerChargeCount > PropellerChargeTime)
                {
                    StartCoroutine(PlayerSkill.HornPropeller());

                    PlayerStatus.IsGround = false;
                }
                else if (PlayerStatus.rb.useGravity == true)
                {
                    if (Time.time - PropellerChargeCount > 0.1f)
                        PlayerStatus.rb.AddForce(Vector3.up * PlayerStatus.JumpPow);
                    else
                        PlayerStatus.rb.AddForce(Vector3.up * PlayerStatus.JumpPow * 0.75f);

                    PlayerStatus.IsGround = false;
                }
            }
            else
            {
                PlayerSkill.PropellerCancel = true;
            }
            PropellerChargeCount = 0;
        }

    }
    public void OnAttack(InputAction.CallbackContext context)
    {

        if (context.canceled)
        {
            IsPush = false;
            return;
        }
        if (!context.started) return;
        if (!IsPush)
        {
            IsPush = true;
        }
    }

    void SPRecovery()
    {
        if (!PlayerStatus.HornAttack && !PlayerStatus.BeamAttack && !PlayerStatus.UseSP)
        {
            PlayerStatus.SPRecoveryDelayCount += Time.deltaTime;
            if (PlayerStatus.SPRecoveryDelayCount >= PlayerStatus.SPRecoveryDelayTime)
            {
                PlayerStatus.SP += (PlayerStatus.FinalMaxSP / 10) * Time.deltaTime;
                if (moveInput.magnitude == 0)
                {
                    PlayerStatus.SP += (PlayerStatus.FinalMaxSP / 10) * Time.deltaTime * 2;
                }
            }
        }
        else if (PlayerStatus.SPRecoveryDelayCount != 0)
        {
            PlayerStatus.SPRecoveryDelayCount = 0;
        }
        if (PlayerStatus.SP > PlayerStatus.FinalMaxSP)
        {
            PlayerStatus.SP = PlayerStatus.FinalMaxSP;
        }
    }
    public void BodyInvincibleStart()
    {
        StartCoroutine(BodyInvincible());
    }
    private IEnumerator BodyInvincible()
    {
        while (PlayerStatus.HitInvincibleCount > 0)
        {
            if (Body[0].enabled == true)
            {
                for(int i = 0; i < Body.Count; i++)
                {
                    Body[i].enabled = false;
                }
            }
            else
            {
                for (int i = 0; i < Body.Count; i++)
                {
                    Body[i].enabled = true;
                }
            }
            yield return new WaitForSeconds(0.1f);
        }
        for (int i = 0; i < Body.Count; i++)
        {
            Body[i].enabled = true;
        }
        PlayerStatus.Invincible = false;
    }


}
