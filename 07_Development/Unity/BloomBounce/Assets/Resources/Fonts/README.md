# Game typography

The current game uses **Noto Sans Regular (400)** for ordinary text and **Noto Sans Bold (700)** for names and headings. The same family is inherited by gameplay, settings, level selection, instructions and the animated title. All text fonts are bundled for offline use. Names use dark colours drawn from their character or piece artwork; body explanations remain neutral.

Noto Sans copyright 2022 The Noto Project Authors. SIL OFL 1.1: `NotoSans-OFL.txt` is included in Resources and ships with the game.

Pinned source: https://github.com/google/fonts/blob/8b0a1d0f5983c89bc2b93f1b5fb55f9e252744b5/ofl/notosans/NotoSans%5Bwdth,wght%5D.ttf

Run `python Tools/prepare-noto-fonts.py` from the Unity project to reproduce both static faces. It requires fontTools (the local workspace copy is in `Logs/FontTools`; a different workstation can install fontTools 4.68.0). The script pins the source in `Logs/TypographySource/noto-source.json` and instantiates `wght=400/700, wdth=100` with updated font names. No font download occurs at game runtime. Direction arrows and home checkmarks are vector `BoardSymbol` elements, since these glyphs are outside Noto Sans's coverage.

## Earlier Nunito assets

The original Nunito files remain for source history; current UI code does not select them.

Copyright 2014 The Nunito Project Authors. Licensed under SIL OFL 1.1; see OFL.txt (included in Resources so the notice ships with the game).

Source: https://github.com/googlefonts/nunito/blob/8c6a9bb9732545b9ed53f29ec5e1ab0ff53c4e6f/fonts/variable/Nunito%5Bwght%5D.ttf

Regular (400) and Bold (700) were instantiated from the official variable font with fontTools 4.68.0, `instantiateVariableFont(font, {"wght": weight}, inplace=True, updateFontNames=True)`. Static TTFs avoid relying on variable-font axis support on mobile. Font outlines are unchanged. Pip and other piece names use the actual Bold face; explanation text uses Regular. The fonts are bundled, with no runtime download or OS font dependency.
