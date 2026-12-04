using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private Image _ammoIconPrefab;

    private readonly List<Image> _icons = new List<Image>();

    public void SetMaxAmmo(int maxAmmoCount)
    {
        for (int iconIndex = _icons.Count; iconIndex < maxAmmoCount; iconIndex++)
        {
            Image icon = Instantiate(_ammoIconPrefab, transform);
            _icons.Add(icon);
        }

        UpdateAmmo(maxAmmoCount);
    }

    public void UpdateAmmo(int currentAmmoCount)
    {
        for (int iconIndex = 0; iconIndex < _icons.Count; iconIndex++)
        {
            _icons[iconIndex].gameObject.SetActive(iconIndex < currentAmmoCount);
        }
    }
}
