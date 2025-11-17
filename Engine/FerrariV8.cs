using NAudio.Wave;
using System.Threading;

class FerrariV8 : Engine
{


    public FerrariV8() 
        : base("Sounds/SF90_StartUp.mp3") // her sendes filepath til base
    {
        
    } 
    
    public override void StartEngine()
    {
       if (IsRunning)
        {
            System.Console.WriteLine("Engine is already running.");
            return;
        }
        else
        {
            using var audioFile = new AudioFileReader(StartSoundPath);
            using var outputDevice = new WaveOutEvent();
            outputDevice.Init(audioFile);
            outputDevice.Play();

            IsRunning = true;

            while (outputDevice.PlaybackState == PlaybackState.Playing)
    {
        System.Threading.Thread.Sleep(100);
    }
           
        }
        
    }

    public override void StopEngine()
    {
        if (!IsRunning)
        {
             System.Console.WriteLine("Engine is already off.");
             return;
        } else
        {
            IsRunning = false;
        }
       
    } 
    
}
