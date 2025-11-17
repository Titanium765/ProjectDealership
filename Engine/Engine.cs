abstract class Engine 
{
    public string StartSoundPath { get; }
    public bool IsRunning { get; protected set; }

    protected Engine(string startSoundPath)
    {
        StartSoundPath = startSoundPath;
    }

    public abstract void StartEngine();
    public abstract void StopEngine();
}