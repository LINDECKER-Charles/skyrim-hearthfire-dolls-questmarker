; Hearthfire Dolls Quest Markers
; Copyright (C) 2027 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname HFDQM_Tracker extends Quest
{Knows which dolls are found, runs the quest of each group of dolls and places its markers, as chosen in the MCM.}

; A doll found stays found: it may be dropped, stored or displayed later. Every choice made in the MCM and every doll
; picked up is only recorded; OnUpdate, which the engine never runs while a menu is open, brings the quests and the
; markers in line with them. That pass can run at any time and as often as needed: it only changes what differs.
;
; The dolls are temporary references of their plugin: the game may not have them in memory until their cell loads, so
; no property can hold them. Each marker starts on an anchor, a persistent reference of the game close to the doll, and
; moves to the doll as soon as the game can give it. Nothing of the game nor of Additional Hearthfire Dolls is edited.
;
; Every property is set by the generator. DollList, DollRefs, Anchors and Places are parallel, grouped by quest in the
; order of ThemeQuests. A save keeps the values it first got: they must not change between releases, so the version
; lives in Version().

Quest[] Property ThemeQuests Auto

Int[] Property FirstDolls Auto
{Rank of the first doll of each quest, then the number of dolls.}

FormList Property DollList Auto

Int[] Property DollRefs Auto
{FormID of each placed doll in AdditionalHearthfireDolls.esp.}

ObjectReference[] Property Anchors Auto
Location[] Property Places Auto
Message Property WelcomeMessage Auto

; Choices made in the MCM. For each quest, modes holds 0 to follow the finds, 1 for shown, 2 for hidden. 0.1.0 wrote these
; same values for its three display modes: the name of the array is what gives them back from its saves.
Bool questsEnabled = True
Bool markersEnabled = True
Bool followNewQuests = True
Int[] modes
Bool[] markersHidden

; Since 0.2.0. A save made before starts it at False, whatever its initial value: False is the default choice.
Bool unlockByHand

; State.
Bool[] found
Bool[] unticked
Bool welcomed
Bool scanPending
Bool busy

; Texts of the MCM, read outside the menu: each comes from a native call that may wait for the next frame.
String[] questNames
String[] dollNames
String[] placeNames
Bool ready

Event OnInit()
	If !found
		modes = new Int[11]
		markersHidden = new Bool[11]
		found = new Bool[41]
		questNames = new String[11]
		dollNames = new String[41]
		placeNames = new String[41]
	EndIf
	Prepare()
EndEvent

; Called by HFDQM_PlayerAlias on every save load. The names are read again: a translation may have been installed.
Function OnGameLoaded()
	busy = False
	Prepare()
EndFunction

; OnInit does not run again in a save that already holds the mod: an array added by a later version is created here.
Function Prepare()
	If !unticked
		unticked = new Bool[41]
	EndIf
	scanPending = True
	RegisterForSingleUpdate(5.0)
EndFunction

; Called by HFDQM_PlayerAlias. The array is missing when a doll is added before the first OnInit: the scan counts it.
Function OnDollTaken(Int aiDoll)
	If found && !found[aiDoll]
		found[aiDoll] = True
		unticked[aiDoll] = False
		RegisterForSingleUpdate(0.5)
	EndIf
EndFunction

; Called by HFDQM_MarkerAlias when the cell of a marker loads, once per marker: a single pass answers them all.
Function OnMarkerNear()
	RegisterForSingleUpdate(0.5)
EndFunction

Event OnUpdate()
	If busy
		RegisterForSingleUpdate(1.0)
		Return
	EndIf
	busy = True
	If scanPending
		scanPending = False
		ReadNames()
		ScanDolls()
		ready = True
	EndIf

	Int theme = 0
	While theme < ThemeQuests.Length
		ApplyTheme(theme)
		theme += 1
	EndWhile

	If !welcomed
		Welcome()
	EndIf
	busy = False
EndEvent

; Tells once how the quests appear. The introduction of a new game hides the HUD and disables the menus: the message waits.
Function Welcome()
	If UnlockedQuests() > 0
		welcomed = True
	ElseIf Game.IsMenuControlsEnabled()
		welcomed = True
		WelcomeMessage.Show()
	Else
		RegisterForSingleUpdate(10.0)
	EndIf
EndFunction

; Version of the mod, checked against the generator by the build.
String Function Version()
	Return "0.2.0"
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Dolls

; Counts the dolls carried, and those on display in Better Skystone Castle. One stored anywhere else before this mod was
; installed leaves no trace the game can give: the player ticks it in the MCM. A doll unticked there stays so until it is
; picked up again.
Function ScanDolls()
	Actor player = Game.GetPlayer()
	ObjectReference display = CastleChest()
	Int i = 0
	While i < found.Length
		If !found[i] && !unticked[i]
			Form doll = DollList.GetAt(i)
			If player.GetItemCount(doll) > 0 || (display && display.GetItemCount(doll) > 0)
				found[i] = True
			EndIf
		EndIf
		i += 1
	EndWhile
EndFunction

; Better Skystone Castle keeps in this persistent chest the dolls it displays. None without that mod, which is optional:
; GetFormFromFile would log an error for a plugin that is not active, so SKSE is asked first.
ObjectReference Function CastleChest()
	String plugin = "BetterSkystoneCastle-HearthfireDolls.esp"
	If !Game.IsPluginInstalled(plugin)
		Return None
	EndIf
	Return Game.GetFormFromFile(0x800, plugin) As ObjectReference
EndFunction

Function ReadNames()
	Int i = 0
	While i < ThemeQuests.Length
		questNames[i] = ThemeQuests[i].GetName()
		i += 1
	EndWhile
	i = 0
	While i < found.Length
		dollNames[i] = DollList.GetAt(i).GetName()
		If Places[i]
			placeNames[i] = Places[i].GetName()
		EndIf
		i += 1
	EndWhile
EndFunction

Bool Function IsFound(Int aiDoll)
	Return found[aiDoll]
EndFunction

Int Function FoundIn(Int aiTheme)
	Return CountFound(FirstDolls[aiTheme], FirstDolls[aiTheme + 1])
EndFunction

Int Function DollsIn(Int aiTheme)
	Return FirstDolls[aiTheme + 1] - FirstDolls[aiTheme]
EndFunction

Int Function TotalFound()
	Return CountFound(0, found.Length)
EndFunction

Int Function CountFound(Int aiFrom, Int aiTo)
	Int count = 0
	While aiFrom < aiTo
		If found[aiFrom]
			count += 1
		EndIf
		aiFrom += 1
	EndWhile
	Return count
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Doll quests

; A group is complete once its dolls are found, whether or not its quest was shown.
Bool Function IsComplete(Int aiTheme)
	Return ThemeQuests[aiTheme].IsCompleted() || FoundIn(aiTheme) == DollsIn(aiTheme)
EndFunction

Bool Function IsQuestShown(Int aiTheme)
	Return questsEnabled && IsQuestWanted(aiTheme)
EndFunction

Int Function UnlockedQuests()
	Int count = 0
	Int theme = 0
	While theme < ThemeQuests.Length
		If IsQuestShown(theme)
			count += 1
		EndIf
		theme += 1
	EndWhile
	Return count
EndFunction

; Objective of a doll in its quest: 10, 20, 30 and 40.
Int Function ObjectiveOf(Int aiTheme, Int aiDoll)
	Return (aiDoll - FirstDolls[aiTheme] + 1) * 10
EndFunction

Function ApplyTheme(Int aiTheme)
	Quest themeQuest = ThemeQuests[aiTheme]
	If themeQuest.IsCompleted()
		Return
	EndIf

	Bool shown = IsQuestShown(aiTheme)
	If themeQuest.IsRunning()
		If shown
			UpdateQuest(themeQuest, aiTheme)
		Else
			HideQuest(themeQuest, aiTheme)
		EndIf
	ElseIf shown && FoundIn(aiTheme) < DollsIn(aiTheme)
		StartQuest(themeQuest, aiTheme)
	EndIf
EndFunction

; Start resets the stages, objectives and aliases left by an earlier run: the doll quests are not Run Once.
Function StartQuest(Quest akQuest, Int aiTheme)
	Int tries = 0
	While akQuest.IsStopping() && tries < 50
		Utility.Wait(0.1)
		tries += 1
	EndWhile
	If !akQuest.Start()
		RegisterForSingleUpdate(10.0)
		Return
	EndIf

	; Before the objectives: a marker switched off, or standing on its anchor, must not show even for a moment.
	PlaceMarkers(akQuest, aiTheme)
	akQuest.SetStage(10)
	Int i = FirstDolls[aiTheme]
	While i < FirstDolls[aiTheme + 1]
		akQuest.SetObjectiveDisplayed(ObjectiveOf(aiTheme, i))
		i += 1
	EndWhile
	; Set either way: the game activates by itself a quest whose objectives appear while no other one is active.
	akQuest.SetActive(followNewQuests)
	UpdateQuest(akQuest, aiTheme)
EndFunction

; The dolls left are counted here: one picked up after its turn in the loop waits for the next pass, its objective too.
Function UpdateQuest(Quest akQuest, Int aiTheme)
	Int left = 0
	Int i = FirstDolls[aiTheme]
	While i < FirstDolls[aiTheme + 1]
		Int objective = ObjectiveOf(aiTheme, i)
		Bool isFound = found[i]
		If isFound != akQuest.IsObjectiveCompleted(objective)
			akQuest.SetObjectiveCompleted(objective, isFound)
		EndIf
		If !isFound
			left += 1
			; An objective no longer completed is not displayed again by the game.
			If !akQuest.IsObjectiveDisplayed(objective)
				akQuest.SetObjectiveDisplayed(objective)
			EndIf
		EndIf
		i += 1
	EndWhile
	PlaceMarkers(akQuest, aiTheme)
	If left == 0
		akQuest.SetStage(100)
		akQuest.Stop()
	EndIf
EndFunction

; The objectives are hidden first: a quest stopped before its completion must leave nothing in the journal.
Function HideQuest(Quest akQuest, Int aiTheme)
	akQuest.SetActive(False)
	Int i = FirstDolls[aiTheme]
	While i < FirstDolls[aiTheme + 1]
		akQuest.SetObjectiveDisplayed(ObjectiveOf(aiTheme, i), False)
		i += 1
	EndWhile
	akQuest.Stop()
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Markers

; An objective whose alias is empty stays in the journal without a marker.
Function PlaceMarkers(Quest akQuest, Int aiTheme)
	Bool shown = markersEnabled && !markersHidden[aiTheme]
	Int i = FirstDolls[aiTheme]
	While i < FirstDolls[aiTheme + 1]
		ReferenceAlias marker = akQuest.GetAlias(i - FirstDolls[aiTheme]) As ReferenceAlias
		ObjectReference target = None
		If shown && !found[i]
			target = TargetOf(i)
		EndIf
		If target != marker.GetReference()
			If target
				marker.ForceRefTo(target)
			Else
				marker.Clear()
			EndIf
		EndIf
		i += 1
	EndWhile
EndFunction

; The doll when the game has it in memory and still shows it, its anchor otherwise.
ObjectReference Function TargetOf(Int aiDoll)
	ObjectReference doll = Game.GetFormFromFile(DollRefs[aiDoll], "AdditionalHearthfireDolls.esp") As ObjectReference
	If doll && !doll.IsDisabled() && !doll.IsDeleted()
		Return doll
	EndIf
	Return Anchors[aiDoll]
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; MCM

; Whether the dolls were counted and the names read at least once.
Bool Function IsReady()
	Return ready
EndFunction

String[] Function QuestTitles()
	Return questNames
EndFunction

String[] Function DollTitles()
	Return dollNames
EndFunction

String[] Function PlaceTitles()
	Return placeNames
EndFunction

Bool Function AreQuestsEnabled()
	Return questsEnabled
EndFunction

Function EnableQuests(Bool abEnable)
	questsEnabled = abEnable
	ApplySoon()
EndFunction

Bool Function AreNewQuestsFollowed()
	Return followNewQuests
EndFunction

Function FollowNewQuests(Bool abFollow)
	followNewQuests = abFollow
EndFunction

Bool Function UnlocksOnFirstFind()
	Return !unlockByHand
EndFunction

Function UnlockOnFirstFind(Bool abUnlock)
	unlockByHand = !abUnlock
	ApplySoon()
EndFunction

; Whether the quest is ticked. A choice made by hand wins over the finds until ForgetChoices.
Bool Function IsQuestWanted(Int aiTheme)
	If modes[aiTheme] == 0
		Return !unlockByHand && FoundIn(aiTheme) > 0
	EndIf
	Return modes[aiTheme] == 1
EndFunction

Function WantQuest(Int aiTheme, Bool abWant)
	If abWant
		modes[aiTheme] = 1
	Else
		modes[aiTheme] = 2
	EndIf
	ApplySoon()
EndFunction

Function WantAllQuests(Bool abWant)
	Int i = 0
	While i < modes.Length
		WantQuest(i, abWant)
		i += 1
	EndWhile
EndFunction

Function ForgetChoices()
	Int i = 0
	While i < modes.Length
		modes[i] = 0
		i += 1
	EndWhile
	ApplySoon()
EndFunction

Bool Function AreMarkersEnabled()
	Return markersEnabled
EndFunction

Function EnableMarkers(Bool abEnable)
	markersEnabled = abEnable
	ApplySoon()
EndFunction

Bool Function AreMarkersShown(Int aiTheme)
	Return !markersHidden[aiTheme]
EndFunction

Function ShowMarkers(Int aiTheme, Bool abShow)
	markersHidden[aiTheme] = !abShow
	ApplySoon()
EndFunction

Function SetFound(Int aiDoll, Bool abFound)
	found[aiDoll] = abFound
	unticked[aiDoll] = !abFound
	ApplySoon()
EndFunction

; Runs once the menu is closed. A scan still pending stays pending and runs with it.
Function ApplySoon()
	RegisterForSingleUpdate(0.1)
EndFunction
