using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CS3.Core;
using CS3.Gameplay.Economy;

namespace CS3.UI.BuyMenu
{
    public class BuyMenu : MonoBehaviour
    {
        [Header("UI")]
        public GameObject buyMenuPanel;
        public Transform weaponListParent;
        
        private bool isOpen;
        private GameObject player;
        
        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (buyMenuPanel != null) buyMenuPanel.SetActive(false);
        }
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.B)) ToggleBuyMenu();
            if (isOpen && Input.GetKeyDown(KeyCode.Escape)) CloseBuyMenu();
        }
        
        public void ToggleBuyMenu()
        {
            if (isOpen) CloseBuyMenu();
            else OpenBuyMenu();
        }
        
        public void OpenBuyMenu()
        {
            isOpen = true;
            if (buyMenuPanel != null) buyMenuPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        public void CloseBuyMenu()
        {
            isOpen = false;
            if (buyMenuPanel != null) buyMenuPanel.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
