
namespace NSP.Ads.Core
{
    public class UnityAdsProvider : IAdProvider
    {
        public string Name => "UnityAds";

        public void Initialize()
        {
        }

        public bool IsBannerReady()
        {
            return true;
        }

        public bool IsInterstitialReady()
        {
            return true;
        }

        public bool IsRewardedReady()
        {
            return true;
        }

        public void ShowBanner()
        {
        }

        public void HideBanner()
        {
        }

        public void ShowInterstitial(
            System.Action<bool> callback)
        {
            callback(true);
        }

        public void ShowRewarded(
            System.Action<bool> callback)
        {
            callback(true);
        }
    }
}