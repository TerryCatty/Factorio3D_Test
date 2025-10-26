using UnityEngine;
using System;

public class CheckBuildings : MonoBehaviour
{

    public event Action onCheckEvent;
    [SerializeField] private float checkRate;

    private float timer;
    
    public static CheckBuildings instance;

    private void Awake()
    {
        instance = this;
        timer = checkRate;
    }


    private void Update()
    {
        timer -= GlobalTime.deltaTime;

        if (timer <= 0)
        {
            onCheckEvent?.Invoke();

            timer = checkRate;
        }
    }
}
