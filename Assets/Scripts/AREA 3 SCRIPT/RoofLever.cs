using UnityEngine;

public class RoofLever : MonoBehaviour // <-- Keep your existing class name!
{
    [Header("Connected Doors")]
    [Tooltip("Drag your Left and Right SlidingBlastDoor objects here")]
    public SlidingBlastDoor[] doorsToOpen;

    // Put this inside whatever function currently turns your light green!
    public void ActivateLever()
    {
        // 1. Your existing code that turns the 3rd light green goes here...

        // 2. Open all connected blast doors
        foreach (SlidingBlastDoor door in doorsToOpen)
        {
            if (door != null)
            {
                door.OpenDoor();
            }
        }
    }
}