using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;

public class AdmobAdsScript : MonoBehaviour
{
    public string appId = "ca-app-pub-3940256099942544~3347511713";


    string bannerId = "ca-app-pub-3940256099942544/6300978111";
    string interId = "ca-app-pub-3940256099942544/1033173712";
    string rewardedId = "ca-app-pub-3940256099942544/5224354917";
    string nativeId = "ca-app-pub-3940256099942544/2247696110";


    BannerView bannerView;
    RewardedAd rewardedAd;

    public static AdmobAdsScript Instance { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(initStatus =>
        {
            print("Ads Initialized !!");
        });

        //LoadBannerAd(); // just for testing
        LoadRewardedAd(); 
    }

    #region Banner 

    public void LoadBannerAd()
    {
        //create a banner
        CreateBannerView();

        //load the banner
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        print("Loading Banner Ad...");
        bannerView.LoadAd(adRequest);
    }   
    
    void CreateBannerView()
    {
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }
        bannerView = new BannerView(bannerId, AdSize.Banner, AdPosition.Top);
    }

    #endregion

    #region Rewarded
    public void LoadRewardedAd()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        RewardedAd.Load(rewardedId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                print("Rewarded Ad Failed To Load !!");
                return;
            }
            print("Rewarded Ad Loaded !!");
            rewardedAd = ad;
            RewardedAdEvents(rewardedAd);
        });
    }

    public void ShowRewardedAd(System.Action onUserEarnedReward)
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                print("User Earned Reward !!");

                onUserEarnedReward?.Invoke();
            });
        }
        else
        {
            print("Rewarded Ad Not Ready To Show !!");
        }
    }   
    
    public void RewardedAdEvents(RewardedAd ad)
    {
        rewardedAd.OnAdPaid += (AdValue adValue) =>
        {
            // Raised when the ad is estimated to have earned money.
        };
        rewardedAd.OnAdImpressionRecorded += () =>
        {
            // Raised when an impression is recorded for an ad.
        };
        rewardedAd.OnAdClicked += () =>
        {
            // Raised when a click is recorded for an ad.
        };
        rewardedAd.OnAdFullScreenContentOpened += () =>
        {
            // Raised when the ad opened full screen content.
        };
        rewardedAd.OnAdFullScreenContentClosed += () =>
        {
            // Raised when the ad closed full screen content.

            // destroy the ad and load a new one to be ready when the user wants to watch another ad.
            rewardedAd.Destroy();
            LoadRewardedAd();
        };
        rewardedAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            // Raised when the ad failed to open full screen content.
        };
    }

    #endregion
}
