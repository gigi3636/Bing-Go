using Godot;
using System.Linq;
using System.Collections.Generic;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; }

    [Export] private AudioStream[] _audioClips;
    [Export] private AudioStreamPlayer _musicPlayer;

    private List<AudioStreamPlayer> _sfxPlayers = new List<AudioStreamPlayer>();

    private List<AudioStreamPlayer> _pausedPlayers = new List<AudioStreamPlayer>();

    private const int MaxSfxPlayers = 8;

    public override void _Ready()
    {
        if (Instance != null)
        {
            QueueFree();
            return;
        }

        Instance = this;

        for (int i = 0; i < MaxSfxPlayers; i++)
        {
            AudioStreamPlayer player = new AudioStreamPlayer();
            AddChild(player);
            _sfxPlayers.Add(player);
        }
    }

    public void PlayMusic(string name)
    {
        AudioStream clip = _audioClips?.FirstOrDefault(c => c != null && c.ResourceName == name);
        if (clip != null && _musicPlayer != null)
        {
            _musicPlayer.Stream = clip;
            _musicPlayer.StreamPaused = false;
            _musicPlayer.Play();
        }
    }

    public void PauseMusic()
    {
        if (_musicPlayer != null)
        {
            _musicPlayer.StreamPaused = true;
        }
    }

    public void ReplayMusic()
    {
        if (_musicPlayer != null)
        {
            _musicPlayer.StreamPaused = false;
            _musicPlayer.Play(0);
        }
    }


    public void StopAllSfx()
    {
        foreach (var player in _sfxPlayers)
        {
            player.Stop();
        }
    }

    public void StopSfx(string pName)
    {
        foreach (var player in _sfxPlayers)
        {
            if (player.Playing && player.Stream != null &&
                System.IO.Path.GetFileNameWithoutExtension(player.Stream.ResourcePath) == pName)
            {
                player.Stop();
            }
        }
    }

    public void PlaySfx(string name, float targetDuration = -1f)
    {
        AudioStream clip = _audioClips?.FirstOrDefault(c => c != null && System.IO.Path.GetFileNameWithoutExtension(c.ResourcePath) == name);

        if (clip != null)
        {
            AudioStreamPlayer playerToUse = _sfxPlayers.FirstOrDefault(p => !p.Playing && !p.StreamPaused);

            if (playerToUse == null)
            {
                playerToUse = _sfxPlayers[0];
            }

            // Audio duration
            double clipLength = clip.GetLength();

            if (targetDuration > 0f && clipLength > 0)
            {
                // Speed for target duration
                playerToUse.PitchScale = (float)(clipLength / targetDuration);
            }
            else
            {
                // Basic speed for other sound
                playerToUse.PitchScale = 1.0f;
            }


            playerToUse.Stream = clip;
            playerToUse.StreamPaused = false;
            playerToUse.Play();

            _sfxPlayers.Remove(playerToUse);
            _sfxPlayers.Add(playerToUse);
        }
    }


    public void Pause()
    {
        _pausedPlayers.Clear();

        if (_musicPlayer != null && _musicPlayer.Playing)
        {
            _musicPlayer.StreamPaused = true;
            _pausedPlayers.Add(_musicPlayer);
        }

        foreach (var player in _sfxPlayers)
        {
            if (player.Playing)
            {
                player.StreamPaused = true;
                _pausedPlayers.Add(player);
            }
        }
    }

    public void Resume()
    {
        foreach (var player in _pausedPlayers)
        {
            if (IsInstanceValid(player))
            {
                player.StreamPaused = false;
            }
        }

        _pausedPlayers.Clear();
    }
}