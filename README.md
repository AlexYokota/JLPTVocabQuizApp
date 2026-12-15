<h1>
  <img src="preview.png" width="72" align="middle" alt="JLPT Vocabulary Quiz icon">
  JLPT Vocabulary Quiz
</h1>

A multiple-choice quiz app for learning Japanese vocabulary, with about 8,500 words sorted by JLPT level from N5 to N1.<br>
Unity · C# · Android · **Retired**, previously published on Google Play as a test app

## Overview

JLPT Vocabulary Quiz drills the vocabulary of the Japanese Language Proficiency Test. You choose one or more JLPT levels, or a custom range of the word list, decide how many questions you want and answer them by picking the right one out of five choices. The quiz can be played in both directions, from Japanese to the English meaning and from the meaning back to the Japanese word, and furigana and romaji can be shown or hidden depending on how much help you want. A second mode lists the vocabulary of your selection for studying before the quiz.

It is my second Unity project, built soon after Kana Memory, and it ran on Google Play for about two years as a test app. I took it down because the constant updates required by changing Google policies were not worth the maintenance for a small side project. The source is kept here as a record of the project.

<table>
  <tr>
    <td width="33%" align="center"><img src="preview1.png" width="100%" alt="The menu with level toggles, custom range and quiz options"></td>
    <td width="33%" align="center"><img src="preview2.png" width="100%" alt="A quiz question with five answer choices"></td>
    <td width="33%" align="center"><img src="preview3.png" width="100%" alt="The vocabulary list of the selected levels"></td>
  </tr>
  <tr>
    <td align="center"><sub><i>The menu: pick levels or a custom range, the number of questions and what to show.</i></sub></td>
    <td align="center"><sub><i>A quiz question with five answer choices and the running score.</i></sub></td>
    <td align="center"><sub><i>The vocabulary list for the selected levels: kanji, furigana, romaji and meaning.</i></sub></td>
  </tr>
</table>

## Features

- **Five JLPT levels.** N5 to N1, which can be combined freely. The word list has 8,497 entries: 675 for N5, 680 for N4, 1,832 for N3, 1,834 for N2 and 3,476 for N1
- **Custom range.** Quiz yourself on any stretch of the word list by entering a start and an end number
- **Both directions.** Japanese to meaning, or meaning to Japanese
- **Adjustable help.** Show or hide furigana and romaji next to the Japanese word
- **Question count.** 10, 25, 50, 100, 150 or 200 questions per round
- **Instant feedback.** The right answer turns green, a wrong pick turns red and shows the correct one
- **Live score.** Questions answered, correct and wrong answers, and the percentage of correct answers
- **No repeats.** Every word is asked at most once per round
- **Vocabulary list.** Browse all words of your selection with kanji, furigana, romaji and meaning

## How it works

The whole app is one scene and one main script, `LoadXmlFile`, plus a small ad script.

### The word list

The vocabulary lives in an XML file, `voc.xml`, with one `<data>` element per word containing an ID, the kanji form, the furigana, the romaji, the English meaning and the JLPT level. At startup the script loads it with `XmlDocument`, selects every `//data-set/data` node with XPath and stores each field in a parallel list.

### Choosing what to ask

The word list is ordered by level, so each level is one contiguous block. Selecting a level finds the first and last index of its tag with `FindIndex` and `FindLastIndex` and copies that block into a quiz pool, one parallel list per field. Several levels simply add several blocks to the pool. A custom range copies the entries between two indices and makes sure the range is at least as long as the number of questions.

### Asking a question

Each question draws a random entry from the pool and removes it, so it cannot come up again in the same round. One of the five answer buttons is picked at random to hold the right answer and marked with the tag `Correct`. The other four get the tag `Wrong` and are filled with entries drawn from the whole word list. Depending on the direction, the prompt is the Japanese word, optionally followed by its furigana and romaji, and the answers are meanings, or the other way around.

### Checking an answer

The first tap on an answer compares the tag of the tapped button with `Correct` or `Wrong`, updates the counters, colors the buttons with two `ColorBlock` presets and tags all buttons as `Checked`. The next tap resets the colors and tags and loads the following question. When the number of answered questions reaches the chosen count, the buttons are disabled. The score text is refreshed every physics tick, and the percentage is the correct answers divided by all answers.

### Vocabulary list

`ShowElements` builds the same pool and instantiates a text prefab for every field of every entry in a grid, four cells per word, so the list is a scrollable table of the selection.

### Advertising

The retired Google Play version showed a smart banner at the bottom of the screen through the Google Mobile Ads Unity plugin, started from `Ads.cs`. The plugin, its Android libraries and the ad unit it used are not part of this repository.

## Opening the project

The project was made with Unity 2019.2.1f1, so open it with that version or a close one in Unity Hub. Newer versions can upgrade it, but the old package versions may need updating.

Because the Google Mobile Ads plugin is not included, `Ads.cs` shows compile errors for the `GoogleMobileAds` namespace. Delete `Ads.cs` and remove the `Ads` component from the scene, and the quiz runs without ads.

## Tech stack

- Unity 2019.2.1f1 and C#
- Unity UI (uGUI) with toggles, input fields, dropdowns and button color blocks
- `System.Xml` (`XmlDocument` and XPath) for the word list
- Google Mobile Ads Unity plugin for the banner ad (not included)

---

All rights reserved.