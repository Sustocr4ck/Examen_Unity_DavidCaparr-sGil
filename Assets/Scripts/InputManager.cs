using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;
    public static InputSystem_Actions input;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
            input = new InputSystem_Actions();
            input.Enable();
        }
        else
        {
            DestroyImmediate(this);
        }
    }
}
