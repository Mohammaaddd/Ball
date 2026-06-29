using UnityEngine;
using UnityEngine.Advertisements;
using UnityEngine.UI;

public class RewardedAds : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] string _androidAdUnitId = "5907489";
    [SerializeField] bool _testMode = true;
    public Button rewardedButton;
    [SerializeField] string _rewardedAdUnitId = "ad-rewarded";

    PlayerMovement playerMovement;

    void Awake()
    {
        InitializeAds();
        
        rewardedButton.interactable = false;
        playerMovement = FindAnyObjectByType<PlayerMovement>();
    }

    public void InitializeAds()
    {
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(_androidAdUnitId, _testMode, this);
        }
    }

    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");

        //we can start requesting ads
        RequestRewarded();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }

    public void RequestRewarded()
    {
        Debug.Log("Loading Ad: " + _rewardedAdUnitId);
        Advertisement.Load(_rewardedAdUnitId, this);
    }

    // Implement a method to execute when the user clicks the button:
    public void ShowAd()
    {
        // Disable the button:
        rewardedButton.interactable = false;
        // Then show the ad:
        Advertisement.Show(_rewardedAdUnitId, this);
    }

    public void OnUnityAdsAdLoaded(string adUnitId)
    {
        Debug.Log("Ad Loaded: " + adUnitId);

        if (adUnitId.Equals(_rewardedAdUnitId))
        {
            // Configure the button to call the ShowAd() method when clicked:
            //rewardedButton.onClick.AddListener(ShowAd);
            // Enable the button for users to click:
            rewardedButton.interactable = true;
        }
    }



    // Implement the Show Listener's OnUnityAdsShowComplete callback method to determine if the user gets a reward:
    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState)
    {
        if (adUnitId.Equals(_rewardedAdUnitId) && showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            Debug.Log("Unity Ads Rewarded Ad Completed");
            // Grant a reward.
            GameManager.instance.PlayerRespawn();
            Debug.Log("reward granted");

            RequestRewarded();
        }
    }

    // Implement Load and Show Listener error callbacks:
    public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Error loading Ad Unit {adUnitId}: {error.ToString()} - {message}");
        // Use the error details to determine whether to try to load another ad.

        RequestRewarded();
    }

    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Error showing Ad Unit {adUnitId}: {error.ToString()} - {message}");
        // Use the error details to determine whether to try to load another ad.
        RequestRewarded();
    }
        
    public void OnUnityAdsShowStart(string adUnitId) { }
    public void OnUnityAdsShowClick(string adUnitId) { }


}
