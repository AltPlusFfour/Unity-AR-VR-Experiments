using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

[RequireComponent(typeof(ARCameraManager))]
public class LightIntensityAR : MonoBehaviour
{
    public ARCameraManager cameraManager;
    public TextMeshProUGUI intensityText;

    void OnEnable()
    {
        cameraManager.frameReceived += OnFrameReceived;
    }

    void OnDisable()
    {
        cameraManager.frameReceived -= OnFrameReceived;
    }

    void OnFrameReceived(ARCameraFrameEventArgs args)
    {
        string output = "";

        if (args.lightEstimation.averageBrightness.HasValue)
        {
            output += "Brightness: " + args.lightEstimation.averageBrightness.Value.ToString("F2") + "\n";
        }

        if (args.lightEstimation.averageIntensityInLumens.HasValue)
        {
            output += "Lumens: " + args.lightEstimation.averageIntensityInLumens.Value.ToString("F1") + " lm\n";
        }

        if (args.lightEstimation.averageColorTemperature.HasValue)
        {
            output += "Color Temp: " + args.lightEstimation.averageColorTemperature.Value.ToString("F0") + " K\n";
        }

        if (output == "")
        {
            output = "No light data yet";
        }

        intensityText.text = output;
    }
}