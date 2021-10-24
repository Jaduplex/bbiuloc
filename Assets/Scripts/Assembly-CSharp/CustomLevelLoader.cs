using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomLevelLoader : MonoBehaviour
{
    public static string levelToLoad;

    private void Start()
    {
        LevelBuilderManager.instance.LoadLevel(levelToLoad);
    }
}
