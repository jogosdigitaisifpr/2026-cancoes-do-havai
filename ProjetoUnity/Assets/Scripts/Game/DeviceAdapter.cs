using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DeviceAdapter : MonoBehaviour
{
    public bool forceMobile;
    [SerializeField] GameObject[] mobileObjects, nonMobileObjects;
    [SerializeField] Light2D global;
    [SerializeField] float defaultLight = .2f;
    [SerializeField] float mobileLight = .7f; 
    public bool isMobile {get; private set;}

    void Awake()
    {
        isMobile = (SystemInfo.deviceType == DeviceType.Handheld) || forceMobile;
        foreach(GameObject obj in mobileObjects)
        {
            if(obj != null)
            {
                obj.SetActive(isMobile);
            }
        }
        foreach(GameObject obj in nonMobileObjects)
        {
            if(obj != null)
            {
                obj.SetActive(!isMobile);
            }
        }

        if (!GameManager.easyMode)
        {
            mobileObjects[3].SetActive(false);
            mobileObjects[4].SetActive(false);
        }
        global.intensity = isMobile ? mobileLight : defaultLight; 
    }
}
