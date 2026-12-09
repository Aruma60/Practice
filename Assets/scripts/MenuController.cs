
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] List<TextMeshProUGUI> menuItems;

    int selectedItem = 0;

    public event Action<int> OnMenuSelected;
    public event Action OnBack;

    [SerializeField] Color highlightedColor = Color.blue;

    void Start()
    {
        menu.SetActive(false);
    }
    public void OpenMenu()
    {
        menu.SetActive(true);
        selectedItem = 0;
        UpdateItemSelection();
    }

    public void CloseMenu()
    {
        menu.SetActive(false);
    }

    public void HandleUpdate()
    {
        int previousSelection = selectedItem;

        if (Input.GetKeyDown(KeyCode.DownArrow))
            selectedItem++;

        else if (Input.GetKeyDown(KeyCode.UpArrow))
            selectedItem--;

        selectedItem = Mathf.Clamp(selectedItem, 0, menuItems.Count - 1);

        if (previousSelection != selectedItem)
            UpdateItemSelection();

        if (Input.GetKeyDown(KeyCode.Z))
        {
            OnMenuSelected?.Invoke(selectedItem);
            CloseMenu();
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            CloseMenu();
            OnBack?.Invoke();
        }
    }

    void UpdateItemSelection()
    {
        for (int i = 0; i < menuItems.Count; i++)
        {
            menuItems[i].color =
                i == selectedItem ? highlightedColor : Color.black;
        }
    }
}
