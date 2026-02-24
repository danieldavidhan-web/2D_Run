using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obs_Ground : MonoBehaviour
{
    public GameObject[] obs;
    private bool is_touched = false;

    private void OnEnable()
    {
        is_touched = false;
        Debug.Log(obs.Length);

        for (int i = 0; i < obs.Length; i++)
        {
            if (Random.Range(0, 1) == 0)
            {
                obs[i].SetActive(true);
            }
            else
            {
                obs[i].SetActive(false);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("터치");
        if (collision.gameObject.tag == "Player" && !is_touched)
        {
            Debug.Log("점수를 얻어라");
            is_touched = true;
            GameManager.instance.Score_Cal(1);
        }
    }

    /*
    private void OnTriggerExit2D(Collider2D collision)
    {
        is_touched = false;
    }
    */
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
