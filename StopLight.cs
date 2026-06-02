using UnityEngine;

public class StopLight : MonoBehaviour
{

    public bool isGreen = true;
    public float greenTime = 5f;
    public float redTime = 5f;

    private float timer = 0f;

    // Update is called once per frame
    void Update()
    {
        //timer += Time.deltaTime;
        //if (isGreen && timer >= greenTime)
        //{
        //    isGreen = false;
        //    timer = 0;
        //    Debug.Log("RED LIGHT");
        //}
        //else if (!isGreen && timer >= redTime)
        //{
        //    isGreen = true;
        //    timer = 0;
        //    Debug.Log("GREEN LIGHT");
        //}
    }
}
