using UnityEngine;

[CreateAssetMenu(fileName = "Datas/AISettings", menuName = "MindLink/AI Settings")]
public class AISettings : ScriptableObject
{
    [SerializeField] private string _responseUrl = "http://localhost:5000/ai";
    [SerializeField] private string _speechUrl = "http://localhost:5000/tts";

    [SerializeField] private string _modelName = "gpt-mini";
    [SerializeField, Range(0f, 1f)] private float _temperature = 0.7f;

    [SerializeField] private bool _logRequests = true;
    [SerializeField, TextArea(20,50)] private string _aiInstructions;

    public string ResponseUrl => _responseUrl;
    public string SpeechUrl => _speechUrl;
    public string ModelName => _modelName;
    public float Temperature => _temperature;
    public bool LogRequests => _logRequests;
    public string SystemInstructions => _aiInstructions;
}