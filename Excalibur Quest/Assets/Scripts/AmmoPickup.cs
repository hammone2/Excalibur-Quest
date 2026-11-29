using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] private int ammoAmount = 10;
    [SerializeField] private int weaponID = 0;

    public void OnPickedUp()
    {
        WeaponController weaponController = PlayerController.Instance.weaponController;
        if (weaponController != null)
        {
            Weapon weapon = weaponController.GetWeaponAtIndex(weaponID);
            if (weapon != null && weapon.weaponType == Weapon.WeaponType.Ranged)
                weapon.AddAmmo(ammoAmount);
        }
    }
}
