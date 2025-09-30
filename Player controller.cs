using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Playercontroller : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float Jump_force = 500.0f;
    float Walk_force = 100.0f;
    float Max_walk_speed = 8.0f;
    public AudioClip audio1;
    public AudioClip audio2;
    public AudioClip audio3;
    AudioSource main_audio;
    GameObject Coin;
    GameObject item_1; //a
    GameObject Score_1;
    GameObject Score_2; //a
    public int score = 0;
    int score_2 = 0; //a

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
        this.Coin = GameObject.Find("Coin");
        this.item_1 = GameObject.Find("item_1"); //a
        this.main_audio = GetComponent<AudioSource>();
        this.Score_1 = GameObject.Find("Score_1");
        this.Score_2 = GameObject.Find("Score_2"); //a
    }

    // Update is called once per frame
    void Update()
    {
        int a = 0;

        if (Input.GetKeyDown(KeyCode.Space) && this.rigid2D.velocity.y == 0)
        {
            this.rigid2D.AddForce(transform.up * this.Jump_force);
            this.main_audio.PlayOneShot(this.audio1);
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            a = 1;
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            a = -1;
        }

        float Player_speed = Mathf.Abs(this.rigid2D.velocity.x);
        if (Player_speed < Max_walk_speed)
        {
            this.rigid2D.AddForce(transform.right * a * Walk_force);
        }
        if (a == 1)
        {
            transform.localScale = new Vector3(0.4f, 0.4f, 0);
        } else if (a == -1)
        {
            transform.localScale = new Vector3(-0.4f, 0.4f, 0);
        }
        animator.speed = Player_speed / 2.0f;
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.name == "Dead_sea")
        {
            SceneManager.LoadScene("GameOver");
        }
        if (other.gameObject.tag == "Enermy")
        {
        if(score_2 == 0)
            {
                SceneManager.LoadScene("GameOver");
            }
            else
            {
                score_2 = score_2 - 1;
                this.main_audio.PlayOneShot(this.audio3);
                Score_2.GetComponent<TextMeshProUGUI>().text = score_2.ToString("F0");
            }
            
        }
        }
    void OnTriggerEnter2D(Collider2D other1)
    {
        if(other1.gameObject.tag == "Coin")
        {
            Destroy(other1.gameObject);
            this.main_audio.PlayOneShot(this.audio2);
            score = score + 10;
            Score_1.GetComponent<TextMeshProUGUI>().text = score.ToString("F0");
        }
       if(other1.gameObject.tag == "item_1")
       {
                Destroy(other1.gameObject);
                this.main_audio.PlayOneShot(this.audio2);
                score_2 += 1;
                Score_2.GetComponent<TextMeshProUGUI>().text = score_2.ToString("F0");
            }
       }
    }
