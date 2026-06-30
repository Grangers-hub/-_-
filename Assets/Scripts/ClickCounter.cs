using UnityEngine;
using System.Collections;

public class ClickCounter : MonoBehaviour
{
    [SerializeField] private float _delay = 0.5f;

    private int _count = 0;
    private bool _isRunning = false;
    private Coroutine _myCoroutine;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_isRunning == false)
            {
                _isRunning = true;
                _myCoroutine = StartCoroutine(CountRoutine());
            }
            else
            {
                _isRunning = false;
                StopCoroutine(_myCoroutine);
            }
        }
    }

    private IEnumerator CountRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_delay);

            _count++;
            Debug.Log("Значение счетчика: " + _count);
        }
    }
}