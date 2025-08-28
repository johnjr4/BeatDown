<!-- Improved compatibility of back to top link: See: https://github.com/othneildrew/Best-README-Template/pull/73 -->
<a id="readme-top"></a>
<!--
*** Thanks for checking out the Best-README-Template. If you have a suggestion
*** that would make this better, please fork the repo and create a pull request
*** or simply open an issue with the tag "enhancement".
*** Don't forget to give the project a star!
*** Thanks again! Now go create something AMAZING! :D
-->

<!-- PROJECT LOGO -->
<br />
<div align="center">
  <a href="https://github.com/github_username/repo_name">
    <img src="https://github.com/user-attachments/assets/40fec41f-48f3-410c-8944-628f7dd43d05" alt="Logo" width="80" height="80">
  </a>

<h3 align="center">BeatDown</h3>

  <p align="center">
    A minimalist mobile-style endless rhythm game
  </p>
</div>




<!-- ABOUT THE PROJECT -->
## About the Project
Hit the shapes in time with the beat as the difficulty ramps up in this minimalist endless rhythm game!



![beatdown](https://github.com/user-attachments/assets/256a4f7d-0f9d-4c7f-bc7c-023eae94b66c)

With an emphasis on simple controls and stimuli, Beat Down tests the player's ability to react and stay focused against an ever-increasing difficulty ramp. What score can you get to?


## Design Focus
This project was an exercise in creating a simple yet addictive game-loop, and using multiple threads to synchronize event-driven development to the precise audio timing.

### Beat-Driven Timing
The bulk of the results of this technical experimentation is found in `Metronome.cs`, which uses the recurrent `OnAudioFilterRead()` calls to schedule beats in a concurrent queue.

With knowledge of the startup time of the audio system (i.e., `AudioSettings.dspTime`) and the startup time of the main-thread game loop (i.e., `Time.time`), some simple math calculating the expected audio buffer latency translates the audio beats into `GameBeat`s, which trigger visual and game-related systems through C# delegates.
In the meantime, sound data (e.g., a metronome click) can be loaded as a "filter" on the Metronome GameObject directly on the audio thread, providing extremely precise timing depending mostly on the sample rate.

Overall, this provides a flexible system with lots of potential for building other beat-related elements on top of.

### Simple Game Loop
Multiple varieties of enemies were tried, such as an enemy that requires you to "flip" it by raising the hammer on the beat, rather than smash it down on the beat. However, after playtesting, it became clear that the heart of the game was maintaining a beat and reacting to enemies as the tempo and speed increases.
This led to the decision to remove enemy varieties in favor of more varied difficulties.

In order to maintain some amount of variety, powerups (which must not be smashed) will be added.


## Future Features
- Additional life powerups
- Dynamic music tracks
- Cosmetics
