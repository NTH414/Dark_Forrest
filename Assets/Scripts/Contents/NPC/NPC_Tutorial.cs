using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC_Tutorial : MonoBehaviour
{
    [SerializeField]
    private float scanRange = 3;

    public bool android = false;
    bool detect = false;
    float height;
    float distance;
    string Name = "L\u1EEF kh\u00E1ch";
    string[] Talk = { "\u01A0... ch\u00E0o b\u1EA1n!", "B\u1EA1n hi\u1EC3u t\u00F4i n\u00F3i g\u00EC kh\u00F4ng...?", "M\u00E0 n\u00E0y... ch\u1ED7 n\u00E0y nguy hi\u1EC3m l\u1EAFm. B\u1EA1n quay v\u1EC1 \u0111i!" };
    static int talkcnt = 0;

    GameObject player;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        Managers.Input.KeyAction -= OnTalk;
        Managers.Input.KeyAction += OnTalk;
    }

    private void Update()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        height = Mathf.Abs(gameObject.transform.position.y - player.transform.position.y);
        distance = Mathf.Abs(gameObject.transform.position.x - player.transform.position.x);
    }

    void OnTalk()
    {
        if(Input.GetKeyDown(KeyCode.F) || android)
        {
            Debug.Log("npc talk");
            if (distance <= scanRange && height <= 1)
            {
                Managers.Input.TouchAction -= player.GetAddComponent<PlayerController>().OnTouch;
                //Managers.Input.KeyAction -= player.GetAddComponent<PlayerController>().OnKeyBoard;
                //Managers.Input.MouseAction -= player.GetAddComponent<PlayerController>().OnMouseClicked;
                if (Talk.Length == talkcnt)
                {
                    Managers.Input.TouchAction += player.GetAddComponent<PlayerController>().OnTouch;
                    //Managers.Input.KeyAction += player.GetAddComponent<PlayerController>().OnKeyBoard;
                    //Managers.Input.MouseAction += player.GetAddComponent<PlayerController>().OnMouseClicked;
                    talkcnt = 0;
                    Managers.UI.CloseAllPopupUI();
                }
                else
                {
                    UI_TalkPopup talk = Managers.UI.ShowPopupUI<UI_TalkPopup>();
                    talk.Name = Name;
                    talk.Talk = Talk[talkcnt];
                    talkcnt++;
                    android = false;
                }
            }
        }
    }
}
