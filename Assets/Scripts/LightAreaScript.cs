using UnityEngine;
using UnityEngine.UIElements;

public class LightAreaScript : MonoBehaviour
{
    public PlayerScript playerScript;

    // Update is called once per frame
    void Update()
    {
        transform.localScale = new Vector3(playerScript.light_level, playerScript.light_level, playerScript.light_level);
    }
}
