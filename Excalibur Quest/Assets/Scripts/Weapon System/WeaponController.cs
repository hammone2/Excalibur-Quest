using UnityEngine;
using System.Collections.Generic;

public class WeaponController : MonoBehaviour
{
    public List<Transform> slots = new List<Transform>();
    public int currentWeaponIndex;
    public Weapon currentWeapon;

    public void EquipWeapon(int index)
    {
        Weapon weapon = slots[index].GetComponent<Weapon>();
        weapon.isEquipped = true;
        SwitchWeapon(index);
    }

    public void SwitchWeapon(int index)
    {
        currentWeaponIndex = index;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] == slots[currentWeaponIndex])
            {
                Weapon weapon = slots[i].GetComponent<Weapon>();

                if (!weapon.isEquipped)
                    continue;

                weapon.gameObject.SetActive(true);
                currentWeapon = weapon;

                if (weapon.weaponType == Weapon.WeaponType.Ranged)
                    HUDManager.Instance.UpdateAmmoText(weapon.GetAmmoCount());
                else
                    HUDManager.Instance.WipeAmmoText();

                continue;
            }

            slots[i].gameObject.SetActive(false);
        }
    }

    public Weapon GetWeaponAtIndex(int index)
    {
        if (index >= 0 && index < slots.Count)
        {
            return slots[index].GetComponent<Weapon>();
        }

        return null;
    }
}
