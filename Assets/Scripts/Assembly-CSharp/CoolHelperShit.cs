using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoolHelperShit : MonoBehaviour
{
    public static string GetStringFromWeb(string site)
    {
        System.Net.WebClient wc = new System.Net.WebClient();
        byte[] raw = wc.DownloadData(site);
        string webData = System.Text.Encoding.UTF8.GetString(raw);
        return webData;
    }
}
