
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] List<TextMeshProUGUI> menuItems;

    [SerializeField] string overworldScene = "Dungeon1";

    int selectedItem = 0;

    [SerializeField] Color highlightedColor = Color.blue;
    [SerializeField] Color normalColor = Color.black;

    void Start()
    {
        UpdateItemSelection();
    }

    void Update()
    {
        HandleUpdate();
    }

    void HandleUpdate()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
            selectedItem++;

        else if (Input.GetKeyDown(KeyCode.UpArrow))
            selectedItem--;

        selectedItem = Mathf.Clamp(selectedItem, 0, menuItems.Count - 1);

        UpdateItemSelection();

        if (Input.GetKeyDown(KeyCode.Z))
            OnItemSelected();
    }

    void UpdateItemSelection()
    {
        for (int i = 0; i < menuItems.Count; i++)
        {
            menuItems[i].color =
                i == selectedItem ? highlightedColor : normalColor;
        }
    }

    void OnItemSelected()
    {
        if (selectedItem == 0)
        {
            SceneManager.LoadScene(overworldScene);
        }
        else if (selectedItem == 1)
        {
            Debug.Log("Credits selected!");
        }
    }


}
