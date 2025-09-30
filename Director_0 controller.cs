using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Director_0controller : MonoBehaviour
{
    float span = 1.0f;
    float delta = 0;
    float span_1 = 5.0f;
    float delta_1 = 0;
    int b = 1;
    int b_b = 1;
    public GameObject Block;
    public GameObject Coin;
    GameObject Player;
    GameObject Score;
    GameObject Score_1;
    GameObject Dead_sea;
    //AudioSource main_audio;
    //public AudioClip audio1;
    float[] array_Coin = { 0, 0 };
    int array_Coin_set = 0;
    int stage = 0;

    // 몬스터 관련
    float delta_2 = 0;
    float delta_2_b = 0;
    public GameObject Enermy;

    // 쉴드 관련
    float delta_3 = 0; //a
    float delta_3_b = 0; //a
    public GameObject item_1; //a

    // Start is called before the first frame update
    void Start()
        {
        Player = GameObject.Find("Player");
        Score =  GameObject.Find("Score");
        Score_1 = GameObject.Find("Score_1");
        Dead_sea = GameObject.Find("Dead_sea");
        item_1 = GameObject.Find("item_1"); //a
        //this.main_audio = GetComponent<AudioSource>();
        //this.main_audio.PlayOneShot(this.audio1);
    }
    // Update is called once per frame
    void Update()
    {   
        // 블록 1초마다 자동생성
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            float a = Random.Range(-3.0f, 3.0f);
            array_Coin[array_Coin_set] = a;
            if (array_Coin[0] == array_Coin[1])
            {
                while (array_Coin[0] == array_Coin[1])
                {
                    a = Random.Range(-3.0f, 3.0f);
                }
            }
            this.delta = 0;
            GameObject Block_set = Instantiate(Block);
            Block_set.transform.position = new Vector3(a, b, 0);
            b = b + 3;
            if (array_Coin_set == 1)
            {
                array_Coin_set = 0;
            } else
            {
                array_Coin_set = 1;
            }
        }
        // 코인 5초마다 생성

        this.delta_1 += Time.deltaTime;
        if (this.delta_1 > 5)
        {
            float a_a = Random.Range(-2.0f, 2.0f);
            GameObject Coin_set = Instantiate(Coin);
            Coin_set.transform.position = new Vector3(a_a, b_b, 0);
            b_b = b_b + 5;
            delta_1 = 0;
        }

        // 몬스터 10초마다 생성
        this.delta_2 += Time.deltaTime;
        if (this.delta_2 > 10)
        {
            float c = Random.Range(0, 2.0f);
            delta_2_b = Player.transform.position.y + c;
            GameObject Enermy_set = Instantiate(Enermy);
            Enermy_set.transform.position = new Vector3(4.3f, delta_2_b, 0);
            delta_2 = 0;
        }

        // 쉴드 15초마다 생성
        this.delta_3 += Time.deltaTime;
        if (this.delta_3 > 15)
        {
            float a_a = Random.Range(-1.5f, 1.5f);
            float c_c = Random.Range(0, 5.0f);
            delta_3_b = Player.transform.position.y + c_c;
            GameObject item_1_set = Instantiate(item_1);
            item_1_set.transform.position = new Vector3(a_a,delta_3_b,0);
            delta_3 = 0;
        }

        float score_score = Player.transform.position.y;

        if (score_score <= 0)
        {
            Score.GetComponent<TextMeshProUGUI>().text = "0";
        }
        else
        {
            Score.GetComponent<TextMeshProUGUI>().text = score_score.ToString("F2");
        }

        if (Player.transform.position.y < Dead_sea.transform.position.y + 2)
        {
            SceneManager.LoadScene("GameOver");
        }

        if ((Player.transform.position.y < 45 && Player.transform.position.y > 40))
        {
            Score.GetComponent<TextMeshProUGUI>().text = "1 Stage";
            Score_1.GetComponent<TextMeshProUGUI>().text = "Congratulations!";
            stage = 1;
        }
        if ((Player.transform.position.y < 85 && Player.transform.position.y > 80))
        {
            Score.GetComponent<TextMeshProUGUI>().text = "2 Stage";
            Score_1.GetComponent<TextMeshProUGUI>().text = "Congratulations!";
            stage = 2;
        }
        if ((Player.transform.position.y < 145 && Player.transform.position.y > 140))
        {
            Score.GetComponent<TextMeshProUGUI>().text = "Final Stage";
            Score_1.GetComponent<TextMeshProUGUI>().text = "Congratulations!";
            stage = 3;
        }
        if ((Player.transform.position.y < 205 && Player.transform.position.y > 200))
        {
            Score.GetComponent<TextMeshProUGUI>().text = "Recode stage";
            Score_1.GetComponent<TextMeshProUGUI>().text = "Congratulations!";
            stage = 4;
        }
        Dead_sea.transform.position = new Vector3(Dead_sea.transform.position.x, Dead_sea.transform.position.y + 0.002f, Dead_sea.transform.position.z);

        if (stage == 1)
        {
            Dead_sea.transform.position = new Vector3(Dead_sea.transform.position.x, Dead_sea.transform.position.y + 0.005f, Dead_sea.transform.position.z);
        }

        if (stage == 2)
        {
            Dead_sea.transform.position = new Vector3(Dead_sea.transform.position.x, Dead_sea.transform.position.y + 0.01f, Dead_sea.transform.position.z);
        }

        if (stage == 3)
        {
            Dead_sea.transform.position = new Vector3(Dead_sea.transform.position.x, Dead_sea.transform.position.y + 0.02f, Dead_sea.transform.position.z);
        }

        if (stage == 4)
        {
            Dead_sea.transform.position = new Vector3(Dead_sea.transform.position.x, Dead_sea.transform.position.y + 0.04f, Dead_sea.transform.position.z);
        }

        if ((Player.transform.position.y - Dead_sea.transform.position.y) < 20)
        {
            Score_1.GetComponent<TextMeshProUGUI>().color = new Color(255, 0, 0);
            float play_dead = Player.transform.position.y - Dead_sea.transform.position.y;
            Score_1.GetComponent<TextMeshProUGUI>().text = "Danger close to dead: " + play_dead.ToString("F0");
        }
        else
        {
            Score_1.GetComponent<TextMeshProUGUI>().color = new Color(255, 255, 255);
            float k = Player.GetComponent<Playercontroller>().score;
            Score_1.GetComponent<TextMeshProUGUI>().text = k.ToString("F0");
        }
    }
}
