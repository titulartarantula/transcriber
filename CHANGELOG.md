# Changelog

Windows and Android are versioned separately and tagged `windows-vX.Y.Z` and `android-vX.Y.Z`.
Add changes under **Unreleased** as you make them; `scripts/release.ps1` moves an app's entries into
its release and uses them as the GitHub release notes.

## Unreleased

### Windows

### Android

## Android 0.3.7 - 2026-12-21

- **No sound warning.** If the microphone sends nothing at all for 15 seconds while you're recording,
  which can happen when a USB or Bluetooth mic connects but passes no sound, a notification sounds (even
  with the screen off) and the app shows "No sound from" the mic, so you can fix it in time. It clears
  when sound comes back, and recording carries on either way. A quiet room doesn't set it off.
- A title that Windows can't use as a file name, like "CON" or "NUL", gets a "_" added to the note's
  file name, so the note still opens when the vault is synced to a PC.

## Windows 0.2.5 - 2026-11-09

- Calls no longer come back with one speaker too many. The speaker box now asks for **People on the call
  (including you)**, and since your microphone is one of them, the call audio is split into one fewer voice
  (4 people on the call → 3 voices on Remote). **Reprocess** asks the same question. With more than one
  source set to split voices, the total can't be divided between them, so each is estimated.
- You can rename a recording after you stop it: **Rename** in the transcript list changes the title until
  its note is saved, and the note's file name and heading use the new title. The title box can also be
  changed while recording; what's in it when you press Stop is used.
- A title that Windows can't use as a file name, like "CON" or "NUL", gets a "_" added instead of failing.

## Windows 0.2.4 - 2026-10-03

- Hint and secondary text is easier to read in the light theme (6:1 contrast, was 3.3:1).

## Android 0.3.6 - 2026-10-03

- The text cursor is easy to see in dark mode. It was drawn in a dark indigo (1.3:1 against the
  background); it, the selection handles and the focused field's underline are now a brighter blue.
- Placeholder text, card outlines and the Delete button meet contrast guidelines in both themes.
- TalkBack reads every setting's name: text fields, switches and pickers were announced without their
  labels. Section titles are headings.

## Windows 0.2.3 - 2026-10-03

- **Reprocess** asks how many voices to separate (Auto, 1 – don't separate, 2…8), with the current
  setting ticked, instead of reusing what the recording was made with.

## Android 0.3.5 - 2026-10-03

- **Reprocess** asks how many voices to separate (Auto, 1 – don't separate, 2…8), with what a new
  recording would use listed first, instead of reusing what the recording was made with.

## Windows 0.2.2 - 2026-10-02

- Transcripts have punctuation and capitals again. Whisper copies the style of what comes before it, so a
  recording that started casually came back as one long lowercase run; it's now always given a punctuated
  opening, followed by your names and jargon.
- A speaker change that lands a word or two into someone's sentence moves to the sentence break.
- A word Whisper splits in two ("Mm" "-hmm") stays with one speaker.

## Android 0.3.4 - 2026-10-02

- Transcripts have punctuation and capitals again. Whisper copies the style of what comes before it, so a
  recording that started casually came back as one long lowercase run; it's now always given a punctuated
  opening, followed by your names and jargon.
- A speaker change that lands a word or two into someone's sentence moves to the sentence break.
- A word Whisper splits in two ("Mm" "-hmm") stays with one speaker.

## Windows 0.2.1 - 2026-10-02

- When someone says "mm-hmm" over a long turn, the talker's words stay with the talker. Needs the
  whisper-server update that returns overlapping turns; with an older server nothing changes.

## Android 0.3.3 - 2026-10-02

- When someone says "mm-hmm" over a long turn, the talker's words stay with the talker. Needs the
  whisper-server update that returns overlapping turns; with an older server nothing changes.

## Windows 0.2.0 - 2026-10-02

- Recording is never blocked by transcription. Stopping a recording queues it, and the new **Transcripts**
  list shows each one's progress with Name speakers, Cancel, Retry, Reprocess, Open note and Delete.
- A transcript waiting for speaker names no longer holds up the next one. The naming dialog's new **Later**
  button leaves it waiting; **Keep labels** saves with the automatic labels.
- Unfinished transcripts, and failed or cancelled ones, survive closing the app. Retry works after a restart.
- Speaker separation runs on the Whisper server when it offers `/v1/audio/diarization` (pyannote
  community-1 on its GPU). Otherwise it runs on this PC as before. New setting: **Separate voices on the
  server when it supports it**.
- New setting **Keep the audio after the note is saved**: keeps each recording's 16 kHz copy so it can be
  reprocessed with different settings later.
- Each transcript shows how long transcription and voice separation took, and where voices were separated.
- Recordings with no voices to tell apart are saved without stopping for the naming dialog.
- Recordings are compressed to AAC (48 kHz mono, 96 kbps, about 43 MB an hour) before they're sent to the
  server and kept, instead of WAV (up to about 1.4 GB an hour while recording). Imported m4a, aac and mp3
  files that are already small are sent as they are.
- Short remarks like "yep" or "yeah okay" made while someone else is talking appear in that person's line
  as "(Speaker 2: yep)" instead of splitting it into separate turns.
- Fewer sentences chopped between speakers when two people talk at once: a fragment under a second in the
  middle of someone's sentence goes back to them.

## Android 0.3.2 - 2026-10-02

- Short remarks like "yep" or "yeah okay" made while someone else is talking appear in that person's line
  as "(Speaker 2: yep)" instead of splitting it into separate turns.
- Fewer sentences chopped between speakers when two people talk at once: a fragment under a second in the
  middle of someone's sentence goes back to them.

## Android 0.3.1 - 2026-10-02

- Transcripts that kept their audio have a **Share audio** button. It sends the original recording through
  Android's share sheet (Drive, Quick Share, email…) to get it off the phone.

## Android 0.3.0 - 2026-09-29

- Recording is never blocked by transcription. Stopping a recording queues it, and a **Transcripts** list
  shows each one's progress with Name speakers, Cancel, Retry, Reprocess and Delete.
- A transcript waiting for speaker names no longer holds up the next one. A notification says when one is
  ready to name. Going back from the naming screen leaves it waiting.
- Unfinished transcripts survive the app being closed or killed, and resume the next time it's opened.
- Speaker separation runs on the Whisper server when it offers `/v1/audio/diarization`, which is faster
  and easier on the battery. Otherwise it runs on the phone as before.
- New setting **Keep audio to reprocess later**.
- Records straight to AAC (16 kHz mono, 48 kbps, about 21 MB an hour) instead of WAV (about 115 MB an
  hour), and sends that file to the server, which also cuts mobile data. A crash still leaves a playable
  file.
- While only transcribing, the background service runs as a data sync service rather than a microphone one.
- **Allow running in background** became **Open battery settings**, which opens Transcriber's App info
  page (Battery → Unrestricted). The app no longer asks for the permission behind the one-tap prompt, which
  Google Play restricts.

## Windows 0.1.1 - 2026-09-26

- Recordings are read without Media Foundation, and finished recordings are no longer left locked, which
  could stop them being cleaned up after a note was saved.
- Notes record which app and version made them (`app:` in the frontmatter).
- Settings shows the version and the commit it was built from.

## Android 0.2.0 - 2026-09-26

- Release builds are signed with a dedicated release key. Uninstall 0.1.x once before installing this
  version; later updates install over it normally.
- Notes record which app and version made them (`app:` in the frontmatter).
- Settings shows the version, build number and commit.

## Android 0.1.1 - 2026-09-25

- Stop recording from the notification without opening the app.
- A "Name the speakers" notification when naming is needed while the app is in the background, instead of
  the naming screen trying to open over other apps.
- Recording and transcription belong to the app rather than the screen, so they survive Android recycling
  the screen during long meetings.
- "Transcript saved" and "Transcription failed" notifications while you're in other apps.
- Settings → Background asks Android to exempt the app from battery optimization.

## Android 0.1.0 - 2026-09-25

- First Android release: record from the phone mic or a Bluetooth, wired or USB headset, transcribe with
  your Whisper server, separate and name speakers on the phone, and save to Obsidian (MCP server or Local
  REST API) or a folder on the phone.

## Windows 0.1.0 - 2026-09-25

- First release: record several microphones and outputs at once, transcribe with your Whisper server,
  separate and name speakers locally, and save to a Markdown folder, the Obsidian Local REST API (with
  certificate pinning for LAN and WireGuard) or an Obsidian MCP server.
