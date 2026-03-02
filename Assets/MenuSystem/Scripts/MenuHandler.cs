using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace MenuSystem.Scripts
{
    [Serializable]
    public struct MenuButton
    {
        public string buttonName;
        public UnityEvent onClick;
    }
    
    public class MenuHandler : MonoBehaviour
    {
        [SerializeField] public List<MenuButton> buttons;

        [SerializeField] private string rootPageName;
        private Stack<string> _pageStack;
        private UIDocument _document;
        private List<VisualElement> _menuPages;
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        
        public void PushMenu(string menuName)
        {
            if (_pageStack.Count == 0)
            {
                _document.rootVisualElement.visible = true;
            }
            
            _pageStack.Push(menuName);
            RenderMenu(menuName);
        }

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
