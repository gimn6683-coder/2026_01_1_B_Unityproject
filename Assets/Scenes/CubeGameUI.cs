using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CubeGameUI : MonoBehaviour
{
  public TextMeshProUGUI Timertext;
  public float Timer;

    //Start is called once before the first execution of Update afer the MonoBehaviour is created

     void Start()
    {
          
    }
    //Start is called once per frame
     void Update()
    {
        Timer += Time.deltaTime;
        Timertext.text = "생존 시간 : " + Timer.ToString("0.00");
    }




}
