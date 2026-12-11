using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }
    private static readonly Weapon defaultWeapon = Weapon.Sword;

    private static readonly int IsHoldingSwordHash = Animator.StringToHash("IsHoldingSword");
    private static readonly int IsHoldingGunHash = Animator.StringToHash("IsHoldingGun");
    private static readonly int SwitchToSwordHash = Animator.StringToHash("SwitchToSword");
    private static readonly int SwitchToGunHash = Animator.StringToHash("SwitchToGun");
    private static readonly int SwingSwordHash = Animator.StringToHash("SwingSword");
    private static readonly int ShootGunHash = Animator.StringToHash("ShootGun");

    private Weapon currentWeapon;
    private Animator animator;
    private int score;

    public static Weapon GetWeapon()
    {
        if (Instance == null) return defaultWeapon;
        return Instance.currentWeapon;
    }

    public static int GetScore()
    {
        if (Instance == null) return 0;
        return Instance.score;
    }

    private void Awake()
    {
        currentWeapon = defaultWeapon;
        score = 0;
    }

    private void OnEnable()
    {
        if (Instance != null)
        {
            Debug.LogWarning($"There seems to be more than one {typeof(Player)} " +
                $"in the same scene. The original {typeof(Player)} has been " +
                "disabled.");
            Instance.gameObject.SetActive(false);
        }

        Instance = this;
        EventSystem.OrbHitEvent += AddScore;
    }

    private void OnDisable()
    {
        Instance = null;
        EventSystem.OrbHitEvent -= AddScore;
    }

    private void Start()
    {
        animator = GetComponent<Animator>();

        if (currentWeapon == Weapon.Sword)
        {
            ToggleSwordInAnimator();
        }
        else
        {
            ToggleGunInAnimator();
        }
    }

    private void Update()
    {
        if (GlobalLevelInfo.paused || Mouse.current == null) return;
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            ChangeWeapon();
        }
    }

    // attacking is in LateUpdate to account for changes in player rotation
    private void LateUpdate()
    {
        if (GlobalLevelInfo.paused || Mouse.current == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
        }
    }

    private void ChangeWeapon()
    {
        if (currentWeapon == Weapon.Sword)
        {
            currentWeapon = Weapon.Gun;
            animator.SetTrigger(SwitchToGunHash);
            ToggleGunInAnimator();
        }
        else
        {
            currentWeapon = Weapon.Sword;
            animator.SetTrigger(SwitchToSwordHash);
            ToggleSwordInAnimator();
        }
        EventSystem.InvokeWeaponChangeEvent();
    }

    private void Attack()
    {
        if (currentWeapon == Weapon.Sword)
        {
            animator.SetTrigger(SwingSwordHash);
        }
        else
        {
            animator.SetTrigger(ShootGunHash);
        }
    }

    private void ToggleSwordInAnimator()
    {
        animator.SetBool(IsHoldingGunHash, false);
        animator.SetBool(IsHoldingSwordHash, true);
    }

    private void ToggleGunInAnimator()
    {
        animator.SetBool(IsHoldingSwordHash, false);
        animator.SetBool(IsHoldingGunHash, true);
    }

    private void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;
        EventSystem.InvokeScoreChangeEvent();
    }
}
