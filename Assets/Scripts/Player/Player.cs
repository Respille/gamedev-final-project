using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player instance;
    private static readonly Weapon defaultWeapon = Weapon.Blade;

    private Weapon currentWeapon;

    public static Weapon GetWeapon()
    {
        if (instance == null) return defaultWeapon;

        return instance.currentWeapon;
    }

    private void Awake()
    {
        currentWeapon = defaultWeapon;
    }

    private void OnEnable()
    {
        if (instance != null)
        {
            Debug.LogWarning("There seems to be more than one Player in the same " +
                "scene. The original Player has been disabled.");
            instance.gameObject.SetActive(false);
        }

        instance = this;
    }

    private void OnDisable()
    {
        instance = null;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            ChangeWeapon();
        }
    }

    private void ChangeWeapon()
    {
        if (currentWeapon == Weapon.Blade)
        {
            currentWeapon = Weapon.Gun;
        }
        else
        {
            currentWeapon = Weapon.Blade;
        }
        EventSystem.InvokeWeaponChange();
    }
}
