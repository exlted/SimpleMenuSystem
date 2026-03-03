using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace MenuSystem.Scripts
{
    /// <summary>
    /// MenuButton is a struct added to connect UnityEvents to a named item in the UI Toolkit
    /// </summary>
    [Serializable]
    public struct MenuButton
    {
        public string buttonName;
        public UnityEvent onClick;
    }
    
    /// <summary>
    /// MenuHandler is the main body of of the SimpleMenuSystem. Most menuing functionality is handled by Unity by default.
    /// This simply adds functionality which is unavailable by default.
    /// </summary>
    public class MenuHandler : MonoBehaviour
    {
        [SerializeField] public List<MenuButton> buttons;

        [SerializeField] private string rootPageName;
        private Stack<string> _pageStack;
        private UIDocument _document;
        private List<VisualElement> _menuPages;
    
        /// <summary>
        /// When starting a scene with a MenuHandler, we do the following 
        /// - Register all items with a .menu_page class in the UI Toolkit Document
        /// - Register all events defined in the buttons List
        /// - Push the rootPageName onto the menu stack
        /// </summary>
        /// <returns></returns>
        private void Start()
        {
            _document = GetComponent<UIDocument>();
            _menuPages = _document.rootVisualElement.Query<VisualElement>(className: "menu_page").ToList();
            
            var rootElement = _document.rootVisualElement;
            foreach (var button in buttons)
            {
                var buttonElement =  rootElement.Q<VisualElement>(button.buttonName);
                buttonElement?.RegisterCallback<NavigationSubmitEvent>(OnNavigationSubmit);
                buttonElement?.RegisterCallback<ClickEvent>(OnClick);
            }

            _pageStack = new Stack<string>();
            PushMenu(rootPageName);
        }

        /// <summary>
        /// Handler for connecting Events from the UI to events defined in the Editor
        /// </summary>
        /// <param name="e">Event Data from the UI</param>
        /// <returns></returns>
        private void OnClick(ClickEvent e)
        {
            foreach (var button in buttons)
            {
                var element = e.target as VisualElement;
                if (element?.name == button.buttonName)
                {
                    button.onClick.Invoke();
                }
            }
        }
        
        /// <summary>
        /// Handler for connecting Events from the UI to events defined in the Editor
        /// </summary>
        /// <param name="e">Event Data from the UI</param>
        /// <returns></returns>
        private void OnNavigationSubmit(NavigationSubmitEvent e)
        {
            foreach (var button in buttons)
            {
                var element = e.target as VisualElement;
                if (element?.name == button.buttonName)
                {
                    button.onClick.Invoke();
                }
            }
        }

        /// <summary>
        /// RenderMenu handles the logic necessary to change which .menu_page item is currently displayed to the screen.
        /// Additionally, it handles placing the focus where it should be on the newly displayed page
        /// </summary>
        /// <param name="menuName">Name of the Menu to be Rendered</param>
        /// <returns></returns>
        private void RenderMenu(string menuName)
        {
            foreach (var child in _menuPages)
            {
                var isSelectedMenu = child.name == menuName;
                if (isSelectedMenu)
                {
                    child.Q(className: "initial-focus")?.Focus();
                }
                child.style.display = isSelectedMenu ?  DisplayStyle.Flex : DisplayStyle.None;
            }
        }
        
        /// <summary>
        /// Public Function available to change which .menu_page we're currently displaying.
        /// PushMenu allows you to define which page is changed to. If you want to return to the previous page, use PopMenu
        /// </summary>
        /// <param name="menuName">Name of the .menu_page to load onto the screen</param>
        /// <returns></returns>
        public void PushMenu(string menuName)
        {
            if (_pageStack.Count == 0)
            {
                _document.rootVisualElement.visible = true;
            }
            
            _pageStack.Push(menuName);
            RenderMenu(menuName);
        }

        /// <summary>
        /// Public Function available t ochange which .menu_page we're currently displaying.
        /// PopMenu always returns to the previously displayed Menu Page. If you want to go to a different one, use PushMenu
        /// </summary>
        /// <returns></returns>
        public void PopMenu()
        {
            _pageStack.Pop();
            RenderMenu(_pageStack.Peek());
            
            if (_pageStack.Count == 0)
            {
                _document.rootVisualElement.visible = false;
            }
        }
    }
}
