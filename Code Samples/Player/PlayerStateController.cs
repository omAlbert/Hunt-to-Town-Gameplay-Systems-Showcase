using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerStateController : MonoBehaviour
{
    private PlayerController playerController;

    private bool isOnDifficultTerrain;
    private float speedDebuffMult;
    private float jumpForceDebuffMult;

    public bool IsOnDifficultTerrain { get { return isOnDifficultTerrain; } }
  
    #region Player actions Getters & Setters

    #region Combat

    private bool isChargedAttackReady;
    //private bool isDoingWhirlwindAttack;

    public bool IsChargedAttackReady { get { return isChargedAttackReady; } set { isChargedAttackReady = value; } }
    //public bool IsDoingWhirlwindAttack { get { return isDoingWhirlwindAttack; } set { isDoingWhirlwindAttack = value; } }

    #endregion

    #region Other
    private bool isInvulnerable;
    public bool IsInvulnerable { get { return isInvulnerable; } set { isInvulnerable = value; } }
    #endregion

    #endregion

    private bool jumpOnAirDone;
    public bool JumpOnAirDone { get { return jumpOnAirDone; } set { jumpOnAirDone = value; } }


    //private bool isGlidingTimeExhausted;
    //public bool IsGlidingTimeExhausted { get { return isGlidingTimeExhausted; } set { isGlidingTimeExhausted = value; } }


    private bool isLookingUp;
    private bool isLookingDown;

    //private float staminaBarValue;
    //public float GlidingStaminaBarValue => staminaBarValue;

    private float wallJumpStartTime;

    private int lastWallJumpDirection;

    private readonly Dictionary<PlayerStateFlag, bool> state = new();
    private readonly Dictionary<PlayerCapability, int> manualBlocks = new();

    #region Capabilities Blocks
    public Dictionary<PlayerCapability, HashSet<PlayerStateFlag>> CapabilityStateBlocks { get; set; }

    public void AddManualBlock(PlayerCapability capability)
    {
        if (!manualBlocks.ContainsKey(capability))
            manualBlocks[capability] = 0;

        manualBlocks[capability]++;
    }

    public void RemoveManualBlock(PlayerCapability capability)
    {
        if (!manualBlocks.ContainsKey(capability)) return;

        manualBlocks[capability] = Mathf.Max(0, manualBlocks[capability] - 1);
    }

    public bool IsBlocked(PlayerCapability capability)
    {
        if (manualBlocks.ContainsKey(capability) && manualBlocks[capability] > 0)
            return true;

        if (CapabilityStateBlocks.TryGetValue(capability, out var stateBlockers))
            return stateBlockers.Any(flag => PlayerIs(flag));

        return false;
    }
    #endregion

    #region Player States
    public void SetState(PlayerStateFlag flag, bool active)
    {
        state[flag] = active;
    }

    public bool PlayerIs(PlayerStateFlag flag)
    {
        return state.TryGetValue(flag, out bool val) && val;
    }
    #endregion

    private void Start()
    {
        playerController = PlayerController.instance;

        var dict = new Dictionary<PlayerCapability, HashSet<PlayerStateFlag>>();

        foreach (var config in playerController.PlayerData.CapabilityBlockConfigs)
            dict[config.capability] = new HashSet<PlayerStateFlag>(config.blockedByStates);

        CapabilityStateBlocks = dict;
    }

    private void Update()
    {

        #region Look Around
        if (playerController.InputsController.PlayerInputMoveDirection.y > 0 && CheckRequirements(PlayerStateFlag.LookAround))
            TimersManager.Instance.StartStopwatch(TimerID.LookAround.LookUp);
        else
            TimersManager.Instance.StopStopwatch(TimerID.LookAround.LookUp);

        if (playerController.InputsController.PlayerInputMoveDirection.y < 0 && CheckRequirements(PlayerStateFlag.LookAround))
            TimersManager.Instance.StartStopwatch(TimerID.LookAround.LookDown);
        else
            TimersManager.Instance.StopStopwatch(TimerID.LookAround.LookDown);


        LookAround(TimersManager.Instance.GetStopwatchTime(TimerID.LookAround.LookUp), isLooking: ref isLookingUp, PanDirection.Up);
        LookAround(TimersManager.Instance.GetStopwatchTime(TimerID.LookAround.LookDown), isLooking: ref isLookingDown, PanDirection.Down);

        #endregion

        //staminaBarValue = TimersManager.Instance.GetCountdownRemaining(TimerID.Glide.Stamina) / playerController.PlayerData.GlidingFallSpeed;


        /*if (PlayerIs(PlayerStateFlag.Grounded) || PlayerIs(PlayerStateFlag.WallSliding))
        {
            IsGlidingTimeExhausted = false;
        }*/

        
        if (playerController.PlayerData.IsSpeedBoosted)
        {
            playerController.PlayerData.SpeedBoostedCounter -= Time.deltaTime;

            if (playerController.PlayerData.SpeedBoostedCounter < 0)
            {
                playerController.PlayerData.IsSpeedBoosted = false;
            }
        }

        if (!PlayerIs(PlayerStateFlag.Jumping) && PlayerIs(PlayerStateFlag.Grounded))
        {
            TimersManager.Instance.SetCountdownWithID(TimerID.Jump.Coyote, playerController.PlayerData.CoyoteTime);
        }

        if (!playerController.InputsController.GlideButtonPressed)
        {
            SetState(PlayerStateFlag.Gliding, false);
        }

        if (PlayerIs(PlayerStateFlag.Attacking) || PlayerIs(PlayerStateFlag.HammerSmash))
        {
            SetState(PlayerStateFlag.Gliding, false);
        }

        #region Jump checks
        if (PlayerIs(PlayerStateFlag.Jumping) && playerController.MovementController.PlayerVelocity.y < 0)
        {
            SetState(PlayerStateFlag.Jumping, false);
            if (!PlayerIs(PlayerStateFlag.WallJumping))
                SetState(PlayerStateFlag.JumpFalling, false);
        }

        if (PlayerIs(PlayerStateFlag.WallJumping) && Time.time - wallJumpStartTime > playerController.PlayerData.WallJumpTime)
        {
            SetState(PlayerStateFlag.WallJumping, false);
        }

        if (JumpOnAirDone && (TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.Coyote) > 0 ||
            TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.LastOnWallTime) > 0))
        {
            JumpOnAirDone = false;
        }

        if (PlayerIs(PlayerStateFlag.JumpingOnAir) && playerController.MovementController.PlayerVelocity.y < 0)
        {
            SetState(PlayerStateFlag.JumpingOnAir, false);
        }

        if (TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.Coyote) > 0 && !PlayerIs(PlayerStateFlag.Jumping) && !PlayerIs(PlayerStateFlag.WallJumping))
        {
            SetState(PlayerStateFlag.JumpCut, false);

            if (!PlayerIs(PlayerStateFlag.Jumping))
                SetState(PlayerStateFlag.JumpFalling, false);
        }

        if (PlayerIs(PlayerStateFlag.HammerJumping) && playerController.MovementController.PlayerVelocity.y < 0)
        {
            SetState(PlayerStateFlag.HammerJumping, false);
        }

        #endregion

        
        if (CheckRequirements(PlayerStateFlag.Jumping))
        {
            SetState(PlayerStateFlag.Jumping, true);
            
            playerController.Jump();
        }
        else if (CheckRequirements(PlayerStateFlag.WallJumping))
        {
            SetState(PlayerStateFlag.WallJumping, true);
            
            wallJumpStartTime = Time.time;
            lastWallJumpDirection = (TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.LastOnWallRightTime) > 0) ? -1 : 1;

            playerController.WallJump(lastWallJumpDirection);
        }
        else if (CheckRequirements(PlayerStateFlag.Gliding))
        {
            SetState(PlayerStateFlag.Gliding, true);

            /*TimersManager.Instance.SetCountdownWithID(TimerID.Glide.Stamina, playerController.PlayerData.GlidingFallTime, () =>
            {
                IsGlidingTimeExhausted = true;
                SetState(PlayerStateFlag.Gliding, false);
            });*/
        }
        else if (CheckRequirements(PlayerStateFlag.JumpingOnAir)) 
        { 
            SetState(PlayerStateFlag.JumpingOnAir, true);
           
            playerController.JumpOnAir();
        }

        if (CheckRequirements(PlayerStateFlag.WallSliding)) 
        {         
            SetState(PlayerStateFlag.Gliding, false);
            playerController.InputsController.GlideButtonPressed = false;
            
            SetState(PlayerStateFlag.WallSliding, true);

            JumpOnAirDone = false;
        }
        else
        {
            SetState(PlayerStateFlag.WallSliding, false);
        }
    }

    public void EndDash()
    {
        SetState(PlayerStateFlag.Dashing, false);
        TimersManager.Instance.CancelCountdown(TimerID.Dash.Performing);

        playerController.AnimationsController.IsDoingAnim = false;

        AddManualBlock(PlayerCapability.Dash);

        TimersManager.Instance.SetCountdownWithID(TimerID.Dash.Cooldown, playerController.PlayerData.DashCooldownTime, () =>
        {
            RemoveManualBlock(PlayerCapability.Dash);
        });
    }

    private void LookAround(float counter, ref bool isLooking, PanDirection panDirection)
    {
        if (counter >= playerController.PlayerData.TimeToLookUpDown && !isLooking)
        {
            CameraManager.instance.PanCameraOnContact(playerController.PlayerData.PanDistance, playerController.PlayerData.PanTime, panDirection, false, true);
            isLooking = true;
        }
        else if (counter < playerController.PlayerData.TimeToLookUpDown && isLooking)
        {
            CameraManager.instance.PanCameraOnContact(playerController.PlayerData.PanDistance, playerController.PlayerData.PanTime, panDirection, true, true);
            isLooking = false;
        }
    }

    public void PlayerIsOnDifficultTerrain(bool isOnTerrain, float speedMult, float jumpForceMult)
    {
        isOnDifficultTerrain = isOnTerrain;
        speedDebuffMult = speedMult;
        jumpForceDebuffMult = jumpForceMult;
    }

    public float GetSpeedMultStat()
    {
        return speedDebuffMult;
    }

    public float GetJumpForceMultStat()
    {
        return jumpForceDebuffMult;
    }

    public void ApplySpeedBoost(float duration)
    {
        playerController.PlayerData.SpeedBoostedCounter = duration;
        playerController.PlayerData.IsSpeedBoosted = true;
    }

    public void ResetAllSates()
    {
        SetState(PlayerStateFlag.Damaged, false);
        SetState(PlayerStateFlag.Dashing, false);
        SetState(PlayerStateFlag.Attacking, false);
        playerController.AnimationsController.IsDoingAnim = false;
                
        SetState(PlayerStateFlag.DyingFalling, false);
        SetState(PlayerStateFlag.Dead, false);
        SetState(PlayerStateFlag.Dashing, false);
    }

    public void CancelPlayerActionsOnBeingDamaged()
    {
        playerController.AnimationsController.CancelIdleAnim();

        if (PlayerIs(PlayerStateFlag.Attacking))
        {
            SetState(PlayerStateFlag.Attacking, false);
            playerController.AttacksController.EndAttack();
            playerController.AnimationsController.StopAnimation();
        }

        if (PlayerIs(PlayerStateFlag.Eating))
        {
            SetState(PlayerStateFlag.Eating, false);
            playerController.AnimationsController.StopAnimation();
        }

        if (PlayerIs(PlayerStateFlag.Dashing))
        {
            EndDash();
        }
    }

    #region Check Requirements for Actions 
    public bool CheckRequirements(PlayerStateFlag stateName)
    {
        ActionRequirementsSO req = playerController.PlayerData.GetActionRequerimentsByState(stateName);

        if (req.ForbiddenStates.Any(PlayerIs)) return false;

        if (req.RequiredActiveTimers.Any(t => !TimersManager.Instance.IsCountdownActive(t.ID)))
            return false;

        if (req.RequiredInactiveTimers.Any(t => TimersManager.Instance.IsCountdownActive(t.ID)))
            return false;

        if (req.RequiredCapabilities.Any(IsBlocked)) return false;

        if (!req.RequiredUnlockedSkills.Any(playerController.PlayerData.IsAbilityUnlocked) && req.RequiredUnlockedSkills.Count > 0) return false;

        if (!req.VelocityX.Check(playerController.MovementController.PlayerVelocity.x)) return false;

        if (!req.VelocityY.Check(playerController.MovementController.PlayerVelocity.y)) return false;

        if (req.RequiresExtraCheck && !ExtraChecks(req)) return false;
        
        return true;
    }

    private bool ExtraChecks(ActionRequirementsSO req)
    {
        switch (req.stateFlag)
        {
            case PlayerStateFlag.Gliding:
                return GlideExtraChecks();
            case PlayerStateFlag.WallSliding:
                return WallSlideExtraChecks();
            case PlayerStateFlag.JumpingOnAir:
                return JumpOnAirExtraChecks();    
            case PlayerStateFlag.LookAround:
                return LookAroundExtraChecks();

        }
        return true;
    }

    public bool GlideExtraChecks()
    {
        return /*!isGlidingTimeExhausted &&*/ playerController.InputsController.GlideButtonPressed;
    }

    public bool WallSlideExtraChecks()
    {
        return (TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.LastOnWallLeftTime) > 0 && playerController.InputsController.PlayerInputMoveDirection.x < 0)
            || (TimersManager.Instance.GetCountdownRemaining(TimerID.Jump.LastOnWallRightTime) > 0 && playerController.InputsController.PlayerInputMoveDirection.x > 0);
    }

    public bool JumpOnAirExtraChecks()
    {
        return !jumpOnAirDone && TimersManager.Instance.GetStopwatchTime(TimerID.Movement.FallTime) > playerController.PlayerData.TimeFallingForDoAirJump;
    }

    public bool LookAroundExtraChecks()
    {
        return Mathf.Abs(playerController.InputsController.PlayerInputMoveDirection.x) == 0;
    }

    #endregion
}
