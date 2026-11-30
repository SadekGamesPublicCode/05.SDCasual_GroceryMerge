using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GenMNSC : Singleton<GenMNSC>
{
    [SerializeField] List<GameObject> panelList = new List<GameObject>();
    [HideInInspector] DataSC data;
    [HideInInspector] SceneMN sceneCtr;
    [HideInInspector] ArcadeSC arcadeCtr;
    [HideInInspector] ChallengeSC challengeCtr;
    [HideInInspector] HomeSC menuCtr;

    [SerializeField] AdsMN adsMN;
    [SerializeField] SoundSC sfxCtr;
    [SerializeField] MainThemeSC themeCtr;
    [SerializeField] InputField inputNewName;
    [SerializeField] GameObject updateNotifyPnl;
    public int deviceType;
    public int curGameMode;
    public string today;
    private int interAdsCount;
    private int targetInterAdsCount;
    public bool isEndGame;
    private void Awake() => DontDestroyOnLoad(this);
    void Start()
    {
        sceneCtr = GameObject.Find("OBJ_SceneControl").GetComponent<SceneMN>();
        data = GameObject.Find("GenMN").GetComponent<DataSC>();
        if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.Android) deviceType = 1;
        else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WebGLPlayer) deviceType = 2;
        HideAllPanel();
        today = (DateTime.Today.Day).ToString();

        interAdsCount = 0;
        targetInterAdsCount = 3;
    }
    void Update() { }
    public void AssistObjectPreload(int sceneOder)
    {
        switch (sceneOder)
        {
            case 1:
                menuCtr = GameObject.Find("MenuMN").GetComponent<HomeSC>();
                break;
            case 2:
                arcadeCtr = GameObject.Find("ArcadeMN").GetComponent<ArcadeSC>();
                arcadeCtr.deviceMode = deviceType;
                curGameMode = 2;
                isEndGame = false;
                break;
            case 3:
                challengeCtr = GameObject.Find("ChallengeMN").GetComponent<ChallengeSC>();
                curGameMode = 3;
                isEndGame = false;
                break;
        }
    }
    private void AssistAdsMn()
    {
        adsMN = GameObject.Find("AdsMN").GetComponent<AdsMN>();
        if (adsMN == null) { print("adsMN null"); }
    }
    #region Handle Switching Scene
    public void OnLoadHome() 
    {
        //update score
        //updtae high level
        curGameMode = 0;
        interAdsCount++;
        if (interAdsCount >= targetInterAdsCount)
        {
            adsMN.ShowAds(1);
            OnToHome();
            interAdsCount = 0;
        }
        else if (interAdsCount < targetInterAdsCount)
        {
            OnToHome();
        }
    }
    public void OnLoadChallenge() => sceneCtr.OnLoadScene(3);
    public void OnLoadArcade() => sceneCtr.OnLoadScene(2);
    public void OnToHome() => sceneCtr.OnLoadScene(1);
    #endregion

    #region Handle Panels
    void IsShowPanel(bool isShow, int panel)
    {
        //1 = setting
        //2 = pause
        //3 = lose
        //4 = win
        //5 = infor
        //6 = rate us
        //7 = credit
        panelList[panel].SetActive(isShow);
    }
    public void OnShowSetting() => IsShowPanel(true, 0);
    public void OnShowPause() => IsShowPanel(true, 1);
    public void OnShowLose() => IsShowPanel(true, 2);
    public void OnShowWin() => IsShowPanel(true, 3);
    public void OnShowInfor() => IsShowPanel(true, 4);
    public void OnShowRate() => IsShowPanel(true, 5);
    public void OnShowCredit() => IsShowPanel(true, 6);
    public void OnShowPromtion() => IsShowPanel(true, 7);
    public void OnHideSetting() => IsShowPanel(false, 0);
    public void OnHidePause() => IsShowPanel(false, 1);
    public void OnHideLose() => IsShowPanel(false, 2);
    public void OnHideWin() => IsShowPanel(false, 3);
    public void OnHideInfor() => IsShowPanel(false, 4);
    public void OnHideRate() => IsShowPanel(false, 5);
    public void OnHideCredit() => IsShowPanel(false, 6);
    public void OnHidePromo() => IsShowPanel(false, 7);
    private void HideAllPanel()
    { 
        OnHideSetting();
        OnHidePause();
        OnHideLose();
        OnHideWin();
        OnHideInfor();
        OnHideRate();
        OnHideCredit();
        OnHidePromo();
    }
    #endregion

    public void OnReplay()
    {
        if(curGameMode == 2)
        {
            arcadeCtr.UpdatePlayerData();
            OnLoadArcade();
        }
        else if(curGameMode == 3)
        {
            challengeCtr.OnUpdatePlayerData();
            OnLoadChallenge();
        }
    }
    public void UpdateHmeUI()
    {
        menuCtr.UpdateHomeInfo();
    }
    public void LoadArcadeFromWin()
    {
        curGameMode = 0;
        interAdsCount += 1;
        if (interAdsCount >= targetInterAdsCount)
        {
            adsMN.ShowAds(1);
            OnLoadArcade();
            interAdsCount = 0;
        }
        else if (interAdsCount < targetInterAdsCount)
        {
            OnLoadArcade();
        }
    }
    public void OnCallbackShowAdsReward() => adsMN.ShowAds(2);
    public void OnChangeName() => data.UpdatePName(inputNewName.text);

    public void OnClearGameScreenToContinue()
    {
        if(curGameMode == 2)
        {
            arcadeCtr.OnEraseCurItemOnScreen();
        }else if(curGameMode == 3)
        {
            challengeCtr.OnEraseCurItemOnScreen();
        }
    }
     public void OnShowNotify()
    {
        updateNotifyPnl.gameObject.SetActive(true);
    }
    public void OnGoesToStore()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.SDSoft.MergeGrocery&pcampaignid=web_share");
        }
        else if (Application.platform == RuntimePlatform.IPhonePlayer) { }
    }
}
