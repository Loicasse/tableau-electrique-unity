using UnityEngine;

public class Disjoncteur : MonoBehaviour
{
    public Light lampe;
    private bool isOn = true;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = Color.green;
        if (lampe != null)
            lampe.enabled = true;
    }

    void OnMouseDown()
    {
        isOn = !isOn;

        if (lampe != null)
            lampe.enabled = isOn;

        if (isOn)
        {
            rend.material.color = Color.green;
        }
        else
        {
            rend.material.color = Color.red;
        }
    }
}