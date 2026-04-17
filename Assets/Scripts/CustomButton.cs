using UnityEngine;
using UnityEngine.Events;

public class CustomButton : MonoBehaviour
{
    [SerializeField] UnityEvent buttonClick;

    public void OnMouseDown()
    {
        buttonClick.Invoke();
    }
}
