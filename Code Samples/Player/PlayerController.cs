using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    #region Controllers

    [Header("Player Controllers")]
    [Space(5f)]
    public static PlayerController instance;

    private AnimationManagerGork animationsController;
    public AnimationManagerGork AnimationsController => animationsController;

    private PlayerMovementController moveController;
    public PlayerMovementController MovementController => moveController;
    
    [SerializeField] private InputsController inputsController;
    public InputsController InputsController => inputsController;

    private PlayerLifeController lifeController;
    public PlayerLifeController LifeController => lifeController;

    private PlayerStateController statesController;
    public PlayerStateController PlayerStateController => statesController;

    private AttacksController attacksController;
    public AttacksController AttacksController => attacksController;

    [SerializeField] private PlayerData playerData;
    public PlayerData PlayerData => playerData;


    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private GroundChecker groundChecker;
    private PlayerSFXController sFXController;

    #endregion
   
    public event Action InteractPressed, PlayerIsDead;

    private InventoryItem itemFish;

    float chargeThreshold = 0.5f;
    bool isCharging = false;

    private GameObject playerGameObject;
    public GameObject PlayerGameObject => playerGameObject;

    private void Awake()
    {
        if (instance == null)
            instance = this;

        moveController = GetComponent<PlayerMovementController>();
        animationsController = GetComponent<AnimationManagerGork>();
        lifeController = GetComponent<PlayerLifeController>();
        statesController = GetComponent<PlayerStateController>();
        attacksController = GetComponent<AttacksController>();
        sFXController = GetComponent<PlayerSFXController>();
        playerGameObject = this.gameObject;
    }

    #region Inputs

    public void OnMoveInputPerformed()
    {
        if (statesController.PlayerIs(PlayerStateFlag.Sleeping))
        {
            WakeUp();
        }
    }

    public void OnJumpInput()
    {
        TimersManager.Instance.SetCountdownWithID(TimerID.Jump.Buffer, playerData.JumpInputBufferTime);
        TimersManager.Instance.SetCountdownWithID(TimerID.Jump.LastPressedAirJumpTime, playerData.JumpInputBufferTime);
    }

    public void OnJumpUpInput()
    {
        if (PlayerStateController.CheckRequirements(PlayerStateFlag.JumpCut))
        {
            PlayerStateController.SetState(PlayerStateFlag.JumpCut, true);
            moveController.StopMovementY();
        }

        if (PlayerStateController.CheckRequirements(PlayerStateFlag.WallJumpCut))
        {
            PlayerStateController.SetState(PlayerStateFlag.WallJumpCut, true);
            moveController.StopMovementY();
        }
    }

    public void OnBaseAttackInputPressed()
    {
        if (!TimersManager.Instance.IsCountdownActive(TimerID.Attacks.HoldTime))
        {
            TimersManager.Instance.SetCountdownWithID(TimerID.Attacks.HoldTime, chargeThreshold, () =>
            {
                if (!isCharging)
                {
                    isCharging = true;
                    PlayerStateController.SetState(PlayerStateFlag.ChargingAttack, true);
                }
            });
        }
    }

    public void OnBaseAttackInpurReleased()
    {
        if (PlayerStateController.IsChargedAttackReady)
            AttacksController.ChargedAttack();
        else
            AttacksController.BasicAttack();

        TimersManager.Instance.CancelCountdown(TimerID.Attacks.HoldTime);

        if (isCharging)
        {
            isCharging = false;
            PlayerStateController.SetState(PlayerStateFlag.ChargingAttack, false);
        }
    }
    #endregion

    public void Jump()
    {
        TimersManager.Instance.CancelCountdown(TimerID.Jump.Buffer);

        sFXController.Jump(transform);
        moveController.PerformJump();
        animationsController.CancelIdleAnim();
    }

    public void JumpOnAir()
    {
        TimersManager.Instance.CancelCountdown(TimerID.Jump.LastPressedAirJumpTime);

        statesController.JumpOnAirDone = true;

        animationsController.IsDoingAnim = true;
        AnimationsController.ChangeAnimationState(GorkAnimationsEnum.AirJump);

        moveController.PerformJumpOnAir();
    }

    public void WallJump(int direction)
    {
        TimersManager.Instance.CancelCountdown(TimerID.Jump.Buffer);

        moveController.PerformWallJump(direction);
    }

    public void HammerRebound()
    {
        if (playerData.IsAbilityUnlocked(PlayerUnlockableSkillsEnum.HammerRebound) && !statesController.IsBlocked(PlayerCapability.HammerRebound))
        {
            animationsController.StopAnimation();
            animationsController.IsDoingAnim = true;
            AnimationsController.ChangeAnimationState(GorkAnimationsEnum.HammerJumping);
            
            PlayerStateController.SetState(PlayerStateFlag.HammerJumping, true);
                        
            moveController.PerformHammerRebound();
            PlayerStateController.SetState(PlayerStateFlag.Attacking, false);
        }
    }
    
    public void Dash()
    {
        if (PlayerStateController.CheckRequirements(PlayerStateFlag.Dashing))
        {
            PlayerStateController.SetState(PlayerStateFlag.Gliding, false);
            PlayerStateController.PlayerIs(PlayerStateFlag.WallJumping);
            PlayerStateController.SetState(PlayerStateFlag.WallSliding, false);
            
            PlayerStateController.SetState(PlayerStateFlag.Dashing, true);
            
            if (PlayerStateController.PlayerIs(PlayerStateFlag.Attacking))
            {
                PlayerStateController.SetState(PlayerStateFlag.Attacking, false);
                animationsController.StopAnimation();
            }

            TimersManager.Instance.SetCountdownWithID(TimerID.Dash.Performing, playerData.DashingTime, () =>
            {
                PlayerStateController.SetState(PlayerStateFlag.Dashing, false);
                PlayerStateController.EndDash();
            });

            moveController.DashPressed(inputsController.PlayerInputMoveDirection.x);
        }
    }

    public void KnockbackOnHitEnemy(float direction)
    {
        PlayerStateController.SetState(PlayerStateFlag.KnockbackOnHitAnEnemy, true);
        TimersManager.Instance.SetCountdownWithID(TimerID.Movement.KnockbackOnHit, PlayerData.KnockbackHitEnemyTime, () =>
        {
            PlayerStateController.SetState(PlayerStateFlag.KnockbackOnHitAnEnemy, false);
        });

        MovementController.AddKnockback(direction, PlayerData.KnockbackHitEnemyForce.x, PlayerData.KnockbackHitEnemyForce.y);
    }

    public void StartSleeping()
    {
        if (!statesController.PlayerIs(PlayerStateFlag.Sleeping))
        {
            statesController.SetState(PlayerStateFlag.Sleeping, true);
            animationsController.HidePlayerSprite(true);
        }
    }

    private void WakeUp()
    {
        //animationsController.ChangeAnimationState(GorkAnimationsEnum.WakeUp.ToString());
    }

    public void EndSleeping()
    {
        animationsController.HidePlayerSprite(false);
        statesController.SetState(PlayerStateFlag.Sleeping, false);
    }

    public void Interact()
    {
        if (InteractPressed != null)
        {
            InteractPressed();
        }
    }

    public void DoLedgeHop()
    {
        moveController.PerformLedgeHop();
    }

    public void DoCornerCorrection(Vector2 direction)
    {
        moveController.PerformCornerCorrection(direction);
    }

    public void OnPlayerGrounded(bool isGrounded)
    {
        if (isGrounded)
        {
            if (PlayerStateController.PlayerIs(PlayerStateFlag.DyingFalling))
            {
                PlayerStateController.SetState(PlayerStateFlag.DyingFalling, false);             
                moveController.StopMovementX();
                AnimationsController.ChangeAnimationState(GorkAnimationsEnum.DyingGround);
                lifeController.PlayerHasDead();
            }

            if (PlayerStateController.PlayerIs(PlayerStateFlag.EnteringFromBelow))
            {
                PlayerStateController.SetState(PlayerStateFlag.EnteringFromBelow, false);
            }
        }
    }

    public void EnterToMapFromBelow()
    {
        PlayerStateController.SetState(PlayerStateFlag.EnteringFromBelow, true);

        inputsController.PlayerInputMoveDirection = new Vector2(moveController.FacingRight ? 1 : -1, moveController.PlayerVelocity.y);

        moveController.PerformOnEnterRoomFromBelow();
    }

    public void PlayerRespawned()
    {
        PlayerStateController.SetState(PlayerStateFlag.StandigUp, true);
        PlayerStateController.SetState(PlayerStateFlag.Dead, false);

        AnimationsController.ChangeAnimationState(GorkAnimationsEnum.StandUpGork);

        LifeController.ModifyHealth(playerData.PlayerCurrrentMaxHealth);
    }

    #region Consumables

    public void TakeConsumable()
    {
        if (PlayerStateController.CheckRequirements(PlayerStateFlag.Eating))
        {
            if (inventoryController.CheckIfItemIsEquipped(EquippableItemsEnum.Consumable))
            {
                PlayerStateController.SetState(PlayerStateFlag.Eating, true);

                moveController.StopMovementX();
                animationsController.IsDoingAnim = true;
                animationsController.SetTrigger("TakeConsumable");
            }
        }
    }

    public void PlayConsumableEffect()
    {
        animationsController.PlayEffect(InventoryController.instance.GetEquippedConsumable());
        InventoryController.instance.GetEquippedConsumable().ApplyEffect(this);
        inventoryController.SumQuantityToEquippedItem(EquippableItemsEnum.Consumable, -1);
    }

    public void EndEatingConsumable()
    {
        animationsController.ResetTrigger("TakeConsumable");
        animationsController.IsDoingAnim = false;
        PlayerStateController.SetState(PlayerStateFlag.Eating, false);
    }

    #endregion

    public void StartFishing(InventoryItem item)
    {
        statesController.SetState(PlayerStateFlag.Fishing, true);
        itemFish = item;
        animationsController.IsDoingAnim = true;
        animationsController.ChangeAnimationState(GorkAnimationsEnum.Fishing);
    }

    public void EndFishing()
    {
        statesController.SetState(PlayerStateFlag.Fishing, false);
        animationsController.IsDoingAnim = false;
        InventoryController.instance.AddItem(itemFish.item, itemFish.quantity);
    }

    public void PlayerDamaged()
    {
        statesController.CancelPlayerActionsOnBeingDamaged();

        PlayerStateController.SetState(PlayerStateFlag.Damaged, true);
        TimersManager.Instance.SetCountdownWithID(TimerID.Damage.Knockback, playerData.KnockbackTime, () =>
        {
            PlayerStateController.SetState(PlayerStateFlag.Damaged, false);
            AnimationsController.IsDoingAnim = false;
        });
    }

    public void EndStandUpAnimation()
    {
        animationsController.IsDoingAnim = false;
        PlayerStateController.SetState(PlayerStateFlag.StandigUp, false);
    }
}
