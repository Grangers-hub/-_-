using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _delay = 0.5f;

    private int _currentValue = 0;
    private bool _isRunning = false;
    private Coroutine _countCoroutine;

    public event Action<int> ValueChanged;

    private void OnEnable()
    {
        _inputReader.InteractButtonPressed += ToggleCounter;
    }

    private void OnDisable()
    {
        _inputReader.InteractButtonPressed -= ToggleCounter;
    }

    private void ToggleCounter()
    {
        if (_isRunning == false)
        {
            _isRunning = true;
            _countCoroutine = StartCoroutine(CountRoutine());
        }
        else
        {
            _isRunning = false;
            if (_countCoroutine != null)
                StopCoroutine(_countCoroutine);
        }
    }

    private IEnumerator CountRoutine()
    {
        var wait = new WaitForSeconds(_delay);

        while (enabled)
        {
            yield return wait;
            _currentValue++;

            ValueChanged?.Invoke(_currentValue);
        }
    }
}