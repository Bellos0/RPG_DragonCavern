using UnityEngine;

public class LogicalScript : MonoBehaviour
{
    public int respawnCodition;
    public static LogicalScript instance;

    private void Awake()
    {
        instance = this;
        respawnCodition = 0;
    }
}
