using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class BackgroundMusicScript : MonoBehaviour
{
    // Songs
    public AudioSource danny;
    public AudioSource haggstrom;
    public AudioSource livingMice;
    public AudioSource miceOnVenus;
    public AudioSource minecraft;
    public AudioSource mutation;
    public AudioSource sweden;
    public AudioSource wetHands;
    public AudioSource pistep;

    // Stores <song, song name>
    private Dictionary<AudioSource, string> songs = new();

    // A list of all the songs
    private List<AudioSource> songList = new();

    // The current song
    private int currentSongIndex;
    public TMP_Text nowPlayingText;

    // If the song is paused
    private bool pauseSong = false;
    public TMP_Text pauseOrPlayText;

    void Start()
    {
        // Add songs to the dictionary
        songs.Add(danny, "danny");
        songs.Add(haggstrom, "haggstrom");
        songs.Add(livingMice, "living mice");
        songs.Add(miceOnVenus, "mice on venus");
        songs.Add(minecraft, "minecraft");
        songs.Add(mutation, "mutation");
        songs.Add(sweden, "sweden");
        songs.Add(wetHands, "wet hands");
        songs.Add(pistep, "pigstep");

        // Add songs to the song list
        songList.AddRange(songs.Keys);

        // Sets current song index to 0
        currentSongIndex = 0;

        // Play all songs initially so they dont lag the game when loaded
        foreach (var song in songList)
        {
            song.Play(); 
        }

        // Pause all songs initially
        foreach (var song in songList)
        {
            // Ensures no overlapping playback at start
            song.Pause(); 
        }

        // Play the first song
        songList[currentSongIndex].Play();
    }

    void Update()
    {
        // If planet sounds are enabled
        if (JSONManager.gameData.GameStats.DoPlanetSounds)
        {
            // If the player isn't on a planet
            if (JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanet == "")
            {
                // If the song isn't paused and isn't playing
                if (!pauseSong && !songList[currentSongIndex].isPlaying)
                {
                    // Play the song
                    songList[currentSongIndex].Play();
                }
            }
            else
            {
                // Pause if not on a planet
                songList[currentSongIndex].Pause();
            }
        }

        // Skip to the next song when N is pressed
        if (Input.GetKeyDown(KeyCode.N))
        {
            // Pause current song before switching
            songList[currentSongIndex].Pause(); 

            // Go to the tart of the songlist
            currentSongIndex = (currentSongIndex + 1) % songList.Count;

            // Play new song
            PlayCurrentSong(); 
        }

        // Pause/play when P is pressed
        if (Input.GetKeyDown(KeyCode.P))
        {
            PauseCurrentSong();
        }
    }

    private void PauseCurrentSong()
    {
        // Toggle pause/play
        if (songList[currentSongIndex].isPlaying)
        {
            // Pause current song
            songList[currentSongIndex].Pause();
            pauseSong = true;
            pauseOrPlayText.text = "Sound paused";

            // Hide now playing display
            nowPlayingText.gameObject.SetActive(false); 
        }
        else // Resume song
        {
            songList[currentSongIndex].Play(); 
            pauseSong = false;
            pauseOrPlayText.text = "Sound resumed"; // Play
        }

        // Show pause/play text
        pauseOrPlayText.gameObject.SetActive(true); 

        // Cancel any previoushiding of pause/play text
        CancelInvoke(nameof(ClosePauseOrPlay));

        // Hide pause/play text after 2 seconds
        Invoke(nameof(ClosePauseOrPlay), 2);
    }

    private void PlayCurrentSong()
    {
        // Play the current song and update the display
        var currentSong = songList[currentSongIndex];
        currentSong.Play();

        // Shows the current song
        nowPlayingText.text = "Now playing: " + songs[currentSong]; 
        nowPlayingText.gameObject.SetActive(true); 

        // Cancel any existing invocation to hide now playing text
        CancelInvoke(nameof(CloseNowPlaying));

        // Maek a new invocation
        Invoke(nameof(CloseNowPlaying), 2); // Hide now playing text after 2 seconds
    }

    private void ClosePauseOrPlay()
    {
        // Hide pause/play text
        pauseOrPlayText.gameObject.SetActive(false); 
    }

    private void CloseNowPlaying()
    {
        // Hide now playing text
        nowPlayingText.gameObject.SetActive(false); 
    }
}
