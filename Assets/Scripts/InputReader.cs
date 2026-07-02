using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    [SerializeField] private int _interactButtonCode = 0;

    public event Action InteractButtonPressed;

    private void Update()
    {
        if (Input.GetMouseButtonDown(_interactButtonCode))
        {
            InteractButtonPressed?.Invoke();
        }
    }
}