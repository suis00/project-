using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Background_controller : MonoBehaviour
{
    AudioSource main_audio;
    public AudioClip audio1;
    GameObject Text_1;
    // Start is called before the first frame update

    IEnumerator a()
    {
        for(int i=0; i<1000; i++)
        {
            yield return new WaitForSeconds(1.0f);
            Text_1.GetComponent<TextMeshProUGUI>().text = "press the S key";
            yield return new WaitForSeconds(1.0f);
            Text_1.GetComponent<TextMeshProUGUI>().text = "";
        }
    }
    void Start()
    {
        this.main_audio = GetComponent<AudioSource>();
        this.main_audio.PlayOneShot(this.audio1);
        Text_1= GameObject.Find("Text");
        StartCoroutine(a());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
