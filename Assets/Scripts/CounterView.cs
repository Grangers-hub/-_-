using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        _counter.ValueChanged += DisplayValue;
    }

    private void OnDisable()
    {
        _counter.ValueChanged -= DisplayValue;
    }

    private void DisplayValue(int newValue)
    {
        Debug.Log("Значение счетчика: " + newValue);
    }
}