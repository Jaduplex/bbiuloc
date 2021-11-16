using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class LevelBuilderUI : MonoBehaviour
{
    [SerializeField]
    TMP_InputField tileInputField;

    [SerializeField]
    TMP_InputField levelLoadInputField;

    [SerializeField]
    TextMeshProUGUI levelErrorText;

    [SerializeField]
    GameObject levelLoadBG;

    [SerializeField]
    GameObject objectPanel;

    private void Awake()
    {
        tileInputField.text = "1";
    }
    public void AddTile(int tileID)
    {
        LevelBuilderManager.instance.BuildTile(tileID, new Vector3(-5, 0, -5));
    }

    public void LoadLevel()
    {
        if(File.Exists(Path.Combine(Application.streamingAssetsPath, levelLoadInputField.text + ".ulf")))
        {
            CustomLevelLoader.levelToLoad = levelLoadInputField.text;
            SceneManager.LoadScene("CustomLevel");
        }
        else
        {
            levelErrorText.text = "No level with the name '" + levelLoadInputField.text + "' found!";
        }
    }

    public void EditLevel()
    {
        if(File.Exists(Path.Combine(Application.streamingAssetsPath, levelLoadInputField.text + ".ulf")))
        {
            LevelBuilderManager.instance.LoadLevel(levelLoadInputField.text);
            levelLoadBG.SetActive(false);
            SetPanelActive();
        }
        else
        {
            levelErrorText.text = "No level with the name '" + levelLoadInputField.text + "' found!";
        }
    }

    public void NewLevel()
    {
        if (!File.Exists(Path.Combine(Application.streamingAssetsPath, levelLoadInputField.text + ".ulf")) & levelLoadInputField.text != "" & levelLoadInputField.text != null)
        {
            File.Create(Path.Combine(Application.streamingAssetsPath, levelLoadInputField.text + ".ulf"));
            LevelBuilderManager.instance.LevelFileName = levelLoadInputField.text;
            levelLoadBG.SetActive(false);
            SetPanelActive();
        }
        else if(File.Exists(Path.Combine(Application.streamingAssetsPath, levelLoadInputField.text + ".ulf")))
        {
            levelErrorText.text = "This level already exists!";
        }
    }

    public void PlayLevel()
    {
        CustomLevelLoader.levelToLoad = LevelBuilderManager.instance.LevelFileName;
        SceneManager.LoadScene("CustomLevel");
    }

    private void Update()
    {
        LevelBuilderManager.instance.tileMoveDistance = int.Parse(tileInputField.text);
    }

    void SetPanelActive()
    {
        objectPanel.SetActive(true);
    }
}
