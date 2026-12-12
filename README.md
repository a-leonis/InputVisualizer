# very much so a WIP, please understand that when using.

# Original Github Repo

https://github.com/kfmike/InputVisualizer

Most of the work in this project came from that repo, so big thanks to kfmike for even starting this project.

# New in version 1.7

- Updated for compatibity with modern systems. As far as I can tell on my PCs, I don't get either system stutters or framerate issues that were reported in the previous version with amd or intel cpus and on my amd, nvidia and intel gpus. Your results may vary.
- Still currently Windows only atm. Sorry.
- Added Com Port forwarding, which allows the use of another input display program (such as retrospy) in conjunction with the visualizer. Requires 3rd party com0com driver installation. See below for more details and instructions.
- Added UI scaling feature as well as other quality of life tweakes regarding the size of the UI as well as scrolling within settings windows.
- Added appearance customization features for the visualizer so that the user can adjust the size, spacing and thickness.
- optional rounding, kinda shotty but kinda works
- added a simple toggle for background transparency instead of just using the background option.
- Added some sort of anti alliasing, its definitely bare bones, but better than nothing.
- New UI elements that are a bit cleaner/modern

PLEASE NOTE

- There are currently unfinished features in this project. Namely the shape menu. This was something I was trying to see if I could get working, but right now we are still limited to rectangles, so as it stands the menu does not do anything.

- The com port forwarding seems to be working, have been able to run it for full stream sessions myself that are 4+ hours long with no issues atm, but may still have issues on other systems.

# com0com Driver installation (PLEASE INSTALL THIS BEFORE ATTEMPTING TO USE THE COM FORWARDING FEATURE. IF YOU DO NOT YOU'RE GONNA HAVE A BAD TIME)

* This also is only neccessary if you are using a retrspy device. X/S Input devices should work natively with this and another program side by side.
* Additionally this has only been tested in conjuntion with Input-Visualizer and RetroSpy NOT EMSpy/NintendoSpy or any other similar software, I cannot say if this will work or not with those programs.

The driver can be found here (sourceforge link at the bottom):
https://com0com.sourceforge.net/

- Please go through the installation and create 2 new virtual com ports, this process should be automated. 
- The first port created will be the port that Input Visualizer sends data to, the second port is the port that your program of choise (usually retrospy) will receive data.
- Once this is installed then open Input visualizer. DO NOT TRY TO CONFIGURE RETROSPY UNTIL AFTER INPUT-VISUALIZER IS SETUP.
- Under The controller type menu select "RetroSpy"
- Go to "menu > Configure Current Input"
- Under the "COM Port" drop down, select the Com Port your retrospy device is using.
- Under the "Forward COM port" drop down, select the first virtual com port you created when you installed com0com.
- customize the button colors if you like, then click ok.
- Launch RetroSpy
- Enable "Don't Filter COM Ports" in the options menu.
- When Selecting the COM port in RetroSpy select the second virtual com port that you made when intsalliong com0com. DO NOT select the same ones that Input-Visualizer is using for either your input display OR the port that Input-Visualizer is using. You WILL get an "Access denied" error message.
- From here you can use RetroSpy like normal. With the Input Visualizer.


# InputVisualizer (original read me contents)

View your PC gamepad and classic retro console controller inputs in an entirely new way.
InputVisualizer allows you to see your controller input graphically over time, including press duration and button mash frequency.
Useful for speedrunners and streamers alike.

**Features**

- PC XInput/DirectInput gamepad, keyboard, and mouse support with customizable input mapping
- RetroSpy/NintendoSpy support for NES, SNES, Sega Genesis, and Playstation 1/2 consoles
- RetroSpy MiSTer script support
- SD2SNES/FXPAK PRO support for SNES hardware using Usb2Snes/QUsb2Snes/SNI
- Customizable display with background transparency for easy integration into streaming layouts
- Displays button press frequency and duration metrics
- Display frame duration metrics for the last button press, configurable per button up to a max of 20 frames
- Compact display view option to only show active buttons
- Option to display illegal d-pad input combinations such as up + down at the same time

![visualizer_sample](https://github.com/kfmike/InputVisualizer/assets/57804306/fda458a9-939a-4f20-98e3-3fccf51d01db)

# OBS Settings

Add InputVisualizer as a "Game Capture" source.

**Transparent Background**
- Check "Allow Transparency" in the game input source properties.
- Set the InputVisualizer background color alpha value to zero (default)

# Frame Counts
When configuring input mappings, there is a column named "Max Frames". If you select a value greater than zero for a specific button, the visualizer will show you how many frames the last button press was, 60fps, up to the maximum frame count specified.
So, if for example you only care about viewing frame duration for the A button up to 5 frames, you would set that button's "Max Frames" to 5, and whenever you do a press between 1f-5f, it will show up in the visualizer display next to the line.

# Compact View
By default, the visualizer will be in compact view, and only show a maximum # of lines. Buttons that are pressed but cannot appear on a line will be displayed below or next to the lines and flash to indicate activity.
If a line opens up, they will move up into the lines and the entire line history will be available for that button.

By selecting "All" in the display configuration for Max Lines, you will have the original functionality of prior versions.

# RetroSpy MiSTer Script Support
You can use this software to view inputs from a MiSTer FPGA by installing the [Retro-Spy MiSTer Script](https://retro-spy.com/wiki/setting-up-retrospy-for-the-mister/)

# SD2SNES/FXPAK PRO Game Support
Please check the following document to see an incomplete list of games that are currently supported:

https://docs.google.com/spreadsheets/d/1nq40DwiOmKDQm1oxOPezcIoIM7wi8jIx71q46V8Fz0k/edit?usp=sharing

You can update InputVisualizer with the current list by replacing the usb2snesGameList.json file with the most recent version here:

https://github.com/kfmike/InputVisualizer/blob/master/usb2snesGameList.json

# Troubleshooting Arduino Serial Port Error / Visualizer freezing issues:
There is a known issue with the latest Windows driver for the usb serial com with some arduino devices.
In order to fix this issue, it is recommended to downgrade to an older driver:

In device manager go to the usb serial CHXXX in the Ports (COM & LPT) section.
Click on update driver and then select the "Let me pick from a list of available drivers on my computer" option.
Select the one from 2013 or 2014.

# Contributing to InputVisualizer

I'm not accepting any pull requests at this time.

I don't have time to properly manage reviewing contributions, and would like to maintain and grow this project at my own pace.

Please feel free to submit issues and bug reports if you come across something that should be added or needs fixing.

This is a fun personal project for me, so I initially added features for what I do most often.
I will do my best to listen to feedback and continue to add new stuff, but it might take time.
I appreciate your patience and support!

# Credits

Game framework and UI libraries: 
  - MonoGame (https://www.monogame.net/)
  - Myra (https://github.com/rds1983/Myra)

RetroSpy signal reader code:
  - https://retro-spy.com/
  - https://github.com/retrospy/RetroSpy




