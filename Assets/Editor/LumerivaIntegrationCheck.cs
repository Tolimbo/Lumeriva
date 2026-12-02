using UnityEngine;
using UnityEditor;

public static class LumerivaIntegrationCheck
{
    [MenuItem("Lumeriva/Integration Check")]
    public static void Run()
    {
        Debug.Log("LUMERIVA_INTEGRATION_OK");
    }
}
