using UnityEngine;

public static class SimpleInput
{
    // Gato (Jugador 1) - Lanza con A, Atrapa con S
    public static bool GatoThrowPressed() => Input.GetKey(KeyCode.A);
    public static bool GatoThrowReleased() => Input.GetKeyUp(KeyCode.A);
    public static bool GatoCatchPressed() => Input.GetKeyDown(KeyCode.S);

    // Ratón (Jugador 2) - Lanza con K, Atrapa con L
    public static bool RatonThrowPressed() => Input.GetKey(KeyCode.K);
    public static bool RatonThrowReleased() => Input.GetKeyUp(KeyCode.K);
    public static bool RatonCatchPressed() => Input.GetKeyDown(KeyCode.L);
}