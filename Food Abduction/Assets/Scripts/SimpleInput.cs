using UnityEngine;

public static class SimpleInput
{
    // TODO Android: aquí luego detectas touch / botones UI
    public static bool ShootPressed() => Input.GetKeyDown(KeyCode.Space);
    public static bool ChargePressed() => Input.GetKeyDown(KeyCode.L);
    public static bool ChargeReleased() => Input.GetKeyUp(KeyCode.L);
}