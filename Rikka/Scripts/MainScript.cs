using Assets.Rikka.Scripts;
using Rikka.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MainScript : MonoBehaviour
{
    [SerializeField] private UI UI;
    [Space]
    [SerializeField] private bool _debugMode;
    public static bool DebugMode { get; private set; }

    private InputActions _actions;

    private List<IUpdatable> _updatables = new List<IUpdatable>();
    public static Action<IUpdatable> AddUpdatable;
    private void Awake()
    {
        RegisterEvents();
        EnableInput();
        Initialize();
        AddUpdatablesToList();

        DebugMode = _debugMode;
    }

    private void EnableInput()
    {
        InputSystem.EnableDevice(Mouse.current);
        _actions = new InputActions();
        _actions.Enable();
    }

    private void Initialize()
    {
        UI.Init(_actions);
    }

    private void AddUpdatablesToList()
    {
       
    }

    private void RegisterEvents()
    {
        AddUpdatable += AddUpdatableToList;
    }

    private void Update()
    {
        InvokeUpdateInUpdatables();
    }
    
    private void AddUpdatableToList(IUpdatable updatable)
    {
        _updatables.Add(updatable);
    }

    private void InvokeUpdateInUpdatables()
    {
        foreach (var updatable in _updatables)
        {
            updatable.Update();
        }
    }
}
