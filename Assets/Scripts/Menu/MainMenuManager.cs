using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance;
    public GameObject[] startMenuList;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ChangeMenuBtn(int index)
    {
        foreach (var menu in startMenuList)
        {
            menu.SetActive(false);
            Debug.Log(menu.name);
        }

        startMenuList[index].SetActive(true);
        Debug.Log(startMenuList[index].name);
    }

}
