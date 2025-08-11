using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    private Controls _controls;

    void Awake()
    {
        _controls = new Controls();
    }

    void OnEnable()
    {
        _controls.Enable();

        _controls.Keyboard.Anykey.performed += OnAnykeyPerformed;
    }

    void OnDisable()
    {
        _controls.Keyboard.Anykey.performed -= OnAnykeyPerformed;

        _controls.Disable();
    }

    private void OnAnykeyPerformed(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadSceneAsync(1);
    }
}
