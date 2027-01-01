; Hearthfire Dolls Quest Markers
; Copyright (C) 2027 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname HFDQM_Config extends SKI_ConfigBase
{SkyUI configuration menu: which doll quests and markers are shown, and which dolls are found.}

; SkyUI shows a page only once OnPageReset returns: the pages only read what HFDQM_Tracker computed outside the menu.
; The $ texts come from Interface/translations/HearthfireDollsQuestMarkers_<language>.txt; the names of the quests,
; dolls and places are already in the language of the game and of Additional Hearthfire Dolls.

HFDQM_Tracker Property Tracker Auto

Int questsOption
Int followOption
Int showAllOption
Int discoverAllOption
Int markersOption
Int[] questOptions
Int[] markerOptions
Int[] dollOptions

Int Function GetVersion()
	Return 1
EndFunction

Event OnConfigInit()
	ModName = "Hearthfire Dolls Quest Markers"
	Pages = new String[3]
	Pages[0] = "$HFDQM_PageQuests"
	Pages[1] = "$HFDQM_PageMarkers"
	Pages[2] = "$HFDQM_PageDolls"
EndEvent

Event OnPageReset(String a_page)
	questsOption = -1
	followOption = -1
	showAllOption = -1
	discoverAllOption = -1
	markersOption = -1
	questOptions = new Int[11]
	markerOptions = new Int[11]
	dollOptions = new Int[41]
	SetCursorFillMode(TOP_TO_BOTTOM)
	If !Tracker.IsReady()
		AddTextOption("$HFDQM_NotReady", "", OPTION_FLAG_DISABLED)
	ElseIf a_page == "$HFDQM_PageMarkers"
		ShowMarkersPage()
	ElseIf a_page == "$HFDQM_PageDolls"
		ShowDollsPage()
	Else
		ShowQuestsPage()
	EndIf
EndEvent

; ---------------------------------------------------------------------------------------------------------------------
; Pages

Function ShowQuestsPage()
	Bool enabled = Tracker.AreQuestsEnabled()
	Int flag = FlagFor(enabled)
	AddHeaderOption("$HFDQM_HeaderQuests")
	questsOption = AddToggleOption("$HFDQM_Quests", enabled)
	followOption = AddToggleOption("$HFDQM_Follow", Tracker.AreNewQuestsFollowed(), flag)
	showAllOption = AddTextOption("$HFDQM_ShowAll", "", flag)
	discoverAllOption = AddTextOption("$HFDQM_DiscoverAll", "", flag)
	AddEmptyOption()
	AddHeaderOption("$HFDQM_HeaderStatus")
	AddTextOption("$HFDQM_Found", Tracker.TotalFound() + " / " + Tracker.DollTitles().Length, OPTION_FLAG_DISABLED)
	AddTextOption("$HFDQM_Version", Tracker.Version(), OPTION_FLAG_DISABLED)

	SetCursorPosition(1)
	AddHeaderOption("$HFDQM_HeaderModes")
	String[] titles = Tracker.QuestTitles()
	Int i = 0
	While i < titles.Length
		If Tracker.IsComplete(i)
			questOptions[i] = AddTextOption(titles[i], "$HFDQM_Completed", OPTION_FLAG_DISABLED)
		Else
			questOptions[i] = AddMenuOption(TitleWithCount(titles[i], i), ModeTexts()[Tracker.ModeOf(i)], flag)
		EndIf
		i += 1
	EndWhile
EndFunction

Function ShowMarkersPage()
	Bool enabled = Tracker.AreMarkersEnabled()
	AddHeaderOption("$HFDQM_HeaderMarkers")
	markersOption = AddToggleOption("$HFDQM_Markers", enabled)

	SetCursorPosition(1)
	AddHeaderOption("$HFDQM_HeaderMarkerList")
	String[] titles = Tracker.QuestTitles()
	Int i = 0
	While i < titles.Length
		If Tracker.IsComplete(i)
			markerOptions[i] = AddTextOption(titles[i], "$HFDQM_Completed", OPTION_FLAG_DISABLED)
		Else
			markerOptions[i] = AddToggleOption(titles[i], Tracker.AreMarkersShown(i), FlagFor(enabled))
		EndIf
		i += 1
	EndWhile
EndFunction

; Six quests in the left column, five in the right one. The place of a doll stays secret until its group is known.
Function ShowDollsPage()
	String[] titles = Tracker.QuestTitles()
	String[] dolls = Tracker.DollTitles()
	String[] places = Tracker.PlaceTitles()
	Int doll = 0
	Int theme = 0
	While theme < titles.Length
		If theme == 6
			SetCursorPosition(1)
		EndIf
		AddHeaderOption(TitleWithCount(titles[theme], theme))
		Bool revealed = Tracker.IsRevealed(theme)
		Int flag = FlagFor(!Tracker.ThemeQuests[theme].IsCompleted())
		Int end = doll + Tracker.DollsIn(theme)
		While doll < end
			String where = "$HFDQM_Undiscovered"
			If Tracker.IsFound(doll)
				where = "$HFDQM_FoundState"
			ElseIf revealed
				where = places[doll]
			EndIf
			dollOptions[doll] = AddTextOption(dolls[doll], where, flag)
			doll += 1
		EndWhile
		AddEmptyOption()
		theme += 1
	EndWhile
EndFunction

Int Function FlagFor(Bool abEnabled)
	If abEnabled
		Return OPTION_FLAG_NONE
	EndIf
	Return OPTION_FLAG_DISABLED
EndFunction

String Function TitleWithCount(String asTitle, Int aiTheme)
	Return asTitle + " (" + Tracker.FoundIn(aiTheme) + "/" + Tracker.DollsIn(aiTheme) + ")"
EndFunction

; In the order of the modes of HFDQM_Tracker.
String[] Function ModeTexts()
	String[] texts = new String[3]
	texts[Tracker.OnDiscovery()] = "$HFDQM_ModeDiscovery"
	texts[Tracker.Always()] = "$HFDQM_ModeAlways"
	texts[Tracker.Never()] = "$HFDQM_ModeNever"
	Return texts
EndFunction

; ---------------------------------------------------------------------------------------------------------------------
; Events

Event OnOptionHighlight(Int a_option)
	If a_option == questsOption
		SetInfoText("$HFDQM_QuestsInfo")
	ElseIf a_option == followOption
		SetInfoText("$HFDQM_FollowInfo")
	ElseIf a_option == showAllOption
		SetInfoText("$HFDQM_ShowAllInfo")
	ElseIf a_option == discoverAllOption
		SetInfoText("$HFDQM_DiscoverAllInfo")
	ElseIf a_option == markersOption
		SetInfoText("$HFDQM_MarkersInfo")
	ElseIf questOptions.Find(a_option) >= 0
		SetInfoText("$HFDQM_ModeInfo")
	ElseIf markerOptions.Find(a_option) >= 0
		SetInfoText("$HFDQM_MarkerInfo")
	ElseIf dollOptions.Find(a_option) >= 0
		SetInfoText("$HFDQM_DollInfo")
	EndIf
EndEvent

Event OnOptionSelect(Int a_option)
	Int theme = markerOptions.Find(a_option)
	Int doll = dollOptions.Find(a_option)
	If a_option == questsOption
		Tracker.EnableQuests(!Tracker.AreQuestsEnabled())
		ForcePageReset()
	ElseIf a_option == followOption
		Tracker.FollowNewQuests(!Tracker.AreNewQuestsFollowed())
		SetToggleOptionValue(followOption, Tracker.AreNewQuestsFollowed())
	ElseIf a_option == showAllOption
		Tracker.SetAllModes(Tracker.Always())
		ForcePageReset()
	ElseIf a_option == discoverAllOption
		Tracker.SetAllModes(Tracker.OnDiscovery())
		ForcePageReset()
	ElseIf a_option == markersOption
		Tracker.EnableMarkers(!Tracker.AreMarkersEnabled())
		ForcePageReset()
	ElseIf theme >= 0
		Tracker.ShowMarkers(theme, !Tracker.AreMarkersShown(theme))
		SetToggleOptionValue(a_option, Tracker.AreMarkersShown(theme))
	ElseIf doll >= 0
		Tracker.SetFound(doll, !Tracker.IsFound(doll))
		ForcePageReset()
	EndIf
EndEvent

Event OnOptionMenuOpen(Int a_option)
	Int theme = questOptions.Find(a_option)
	If theme >= 0
		SetMenuDialogOptions(ModeTexts())
		SetMenuDialogStartIndex(Tracker.ModeOf(theme))
		SetMenuDialogDefaultIndex(Tracker.OnDiscovery())
	EndIf
EndEvent

; The index is negative when the dialog is left without a choice.
Event OnOptionMenuAccept(Int a_option, Int a_index)
	Int theme = questOptions.Find(a_option)
	If theme >= 0 && a_index >= 0
		Tracker.SetMode(theme, a_index)
		SetMenuOptionValue(a_option, ModeTexts()[a_index])
	EndIf
EndEvent

Event OnOptionDefault(Int a_option)
	Int questIndex = questOptions.Find(a_option)
	Int theme = markerOptions.Find(a_option)
	If questIndex >= 0
		OnOptionMenuAccept(a_option, Tracker.OnDiscovery())
	ElseIf a_option == questsOption && !Tracker.AreQuestsEnabled()
		OnOptionSelect(a_option)
	ElseIf a_option == followOption && !Tracker.AreNewQuestsFollowed()
		OnOptionSelect(a_option)
	ElseIf a_option == markersOption && !Tracker.AreMarkersEnabled()
		OnOptionSelect(a_option)
	ElseIf theme >= 0 && !Tracker.AreMarkersShown(theme)
		OnOptionSelect(a_option)
	EndIf
EndEvent
