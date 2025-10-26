using System;
using UnityEngine;

public class GlobalTime : MonoBehaviour
{
    public static float timeScale = 1f;

    public static float deltaTime => Time.unscaledDeltaTime * timeScale; 
    public static float fixedDeltaTime => Time.fixedUnscaledDeltaTime * timeScale; 

    public static GlobalTime instance;


}
