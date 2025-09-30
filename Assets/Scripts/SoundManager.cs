using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public GameObject bowDraw;
    public GameObject bowRelease;
    public GameObject arrowFly;
    public GameObject arrowHit;

    public void CreateSound(GameObject sound)
    {
        Debug.Log(sound.name);
        Instantiate(sound);
    }
}
