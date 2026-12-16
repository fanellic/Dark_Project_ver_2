using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TurnOffLights : MonoBehaviour
{
    public enum LampState
    {
        On = 0,
        Off = 1
        //Broken = 2
    }

    [Header("State Materials (Order: On, Off, Broken)")]
    [SerializeField] private Material[] stateMaterials = new Material[2];
    [SerializeField] private LampState currentState = LampState.On;
    private Renderer[] childRenderers;
    private Light[] childLights;


    private void Awake()
    {
        childRenderers = GetComponentsInChildren<Renderer>(true);
        SetLampState(currentState);
        childLights = GetComponentsInChildren<Light>(true);
    }

    public void SetLampState(LampState newState)
    {
        Material targetMat = stateMaterials[(int)newState];
        if (targetMat == null) return;

        currentState = newState;

        foreach (Renderer rend in childRenderers)
        {
            Material[] mats = rend.sharedMaterials;
            bool changed = false;

            for (int i = 0; i < mats.Length; i++)
            {
                // Replace any slot currently using one of our 3 lamp state materials
                if (IsLampStateMaterial(mats[i]) && mats[i] != targetMat)
                {
                    mats[i] = targetMat;
                    changed = true;
                }
            }

            if (changed)
            {
                rend.sharedMaterials = mats;
            }
        }
    }

    private bool IsLampStateMaterial(Material mat)
    {
        for (int i = 0; i < stateMaterials.Length; i++)
        {
            if (stateMaterials[i] == mat) return true;
        }
        return false;
    }


    private void Update()
    {
        // Example test: Cycle through the 3 states when Spacebar is released
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            LampState nextState = (LampState)(((int)currentState + 1) % stateMaterials.Length);
            SetLampState(nextState);
            bool isLightOn = (currentState == LampState.On);
            foreach (Light light in childLights)
            {
                light.enabled = isLightOn;
            }
        }
    }
}
