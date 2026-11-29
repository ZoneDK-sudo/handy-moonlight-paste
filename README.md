# handy-moonlight-paste

Lets [Handy](https://github.com/cjpais/Handy) speech-to-text work inside a [Moonlight](https://github.com/moonlight-stream/moonlight-qt) game-streaming window on Windows.

## The problem

Handy runs on the client PC, puts the transcript on the client clipboard and presses Ctrl+V.
Moonlight forwards that Ctrl+V to the host, which pastes the **host's** clipboard, not the transcript.

## The fix

Handy has an `external_script` paste method (hidden in the Windows settings UI, but supported by the backend).
`HandyPaste.exe` is that script:

- **Moonlight / Artemis focused:** copies the text to the clipboard and sends **Ctrl+Alt+Shift+V**,
  Moonlight's built-in "type clipboard text on the host" combo.
- **Anything else focused:** normal Ctrl+V paste.
- The previous clipboard text is restored afterwards.

## Install (on the client PC)

1. Copy `HandyPaste.cs` and `install.ps1` to `%LOCALAPPDATA%\HandyMoonlight\`.
2. Build it with the C# compiler that ships with Windows:

   ```powershell
   cd "$env:LOCALAPPDATA\HandyMoonlight"
   C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /platform:x64 /target:winexe /out:HandyPaste.exe HandyPaste.cs
   ```

3. Point Handy at it (backs up settings, closes Handy):

   ```powershell
   powershell -ExecutionPolicy Bypass -File "$env:LOCALAPPDATA\HandyMoonlight\install.ps1"
   ```

4. Start Handy again if it didn't reopen.

Undo: run `install.ps1 -Undo`.

## Notes

- Don't change Handy's **Paste Method** dropdown afterwards: `External Script` isn't listed on Windows, so picking anything resets it.
- Tested with Handy 0.10.2 and Moonlight 6.2 streaming to an Apollo host.
